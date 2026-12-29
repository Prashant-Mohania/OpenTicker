using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using OpenTicker.DependencyInjection;
using OpenTicker.Utilities;
using OpenTicker.Utilities.Entities;
using OpenTicker.Utilities.Enums;
using OpenTicker.Utilities.Interfaces;
using OpenTicker.Utilities.Interfaces.Managers;
using OpenTicker.Utilities.Managers;
using OpenTicker.Utilities.Models;
using OpenTicker.Utilities.Temps;

namespace OpenTicker.Tests;

[Collection("TickerFunctionProviderState")]
public class ChangeListenerTests : IDisposable
{
    private const string Function = "TestFunction";
    private readonly ITickerPersistenceProvider<TimeTickerEntity, CronTickerEntity> _store =
        Substitute.For<ITickerPersistenceProvider<TimeTickerEntity, CronTickerEntity>>();
    private readonly IOpenTickerDispatcher _dispatcher = Substitute.For<IOpenTickerDispatcher>();
    private readonly List<OpenTickerChange> _changes = new();
    private readonly TickerManager<TimeTickerEntity, CronTickerEntity> _manager;

    public ChangeListenerTests()
    {
        TickerFunctionProvider.RegisterFunctions(new Dictionary<string, (string, TickerTaskPriority, TickerFunctionDelegate, int)>
        {
            [Function] = ("", TickerTaskPriority.Normal, (_, _, _) => Task.CompletedTask, 0)
        });
        TickerFunctionProvider.Build();

        var clock = Substitute.For<ITickerClock>();
        clock.UtcNow.Returns(DateTime.UtcNow);
        // The first listener always fails, which must not reach the caller or the next listener.
        var sender = new ChangeListenerNotificationSender(new IOpenTickerChangeListener[] { new FailingListener(), new Listener(_changes) });
        _manager = new TickerManager<TimeTickerEntity, CronTickerEntity>(_store, Substitute.For<IOpenTickerHostScheduler>(), clock, sender,
            new TickerExecutionContext(), _dispatcher);
    }

    public void Dispose() => TickerFunctionProvider.Build();

    private static TimeTickerEntity Time() => new() { Id = Guid.NewGuid(), Function = Function, ExecutionTime = DateTime.UtcNow.AddHours(1) };
    private static CronTickerEntity Cron() => new() { Id = Guid.NewGuid(), Function = Function, Expression = "0 0 * * * *" };

    [Fact]
    public async Task Every_change_to_a_time_ticker_is_reported()
    {
        ITimeTickerManager<TimeTickerEntity> time = _manager;
        _store.RemoveTimeTickers(Arg.Any<Guid[]>(), Arg.Any<CancellationToken>()).Returns(1);

        Assert.True((await time.AddAsync(Time())).IsSucceeded);
        await AssertReportedAsync(OpenTickerChangeSubject.TimeTicker, OpenTickerChangeAction.Added, () => time.AddAsync(Time()));
        await AssertReportedAsync(OpenTickerChangeSubject.TimeTicker, OpenTickerChangeAction.Updated, () => time.UpdateAsync(Time()));
        await AssertReportedAsync(OpenTickerChangeSubject.TimeTicker, OpenTickerChangeAction.Removed, () => time.DeleteAsync(Guid.NewGuid()));
        await AssertReportedAsync(OpenTickerChangeSubject.TimeTicker, OpenTickerChangeAction.Added, () => time.AddBatchAsync(new List<TimeTickerEntity> { Time() }));
        await AssertReportedAsync(OpenTickerChangeSubject.TimeTicker, OpenTickerChangeAction.Updated, () => time.UpdateBatchAsync(new List<TimeTickerEntity> { Time() }));
        await AssertReportedAsync(OpenTickerChangeSubject.TimeTicker, OpenTickerChangeAction.Removed, () => time.DeleteBatchAsync(new List<Guid> { Guid.NewGuid() }));
    }

    [Fact]
    public async Task Every_change_to_a_cron_ticker_is_reported()
    {
        ICronTickerManager<CronTickerEntity> cron = _manager;
        _store.RemoveCronTickers(Arg.Any<Guid[]>(), Arg.Any<CancellationToken>()).Returns(1);

        await AssertReportedAsync(OpenTickerChangeSubject.CronTicker, OpenTickerChangeAction.Added, () => cron.AddAsync(Cron()));
        await AssertReportedAsync(OpenTickerChangeSubject.CronTicker, OpenTickerChangeAction.Updated, () => cron.UpdateAsync(Cron()));
        await AssertReportedAsync(OpenTickerChangeSubject.CronTicker, OpenTickerChangeAction.Removed, () => cron.DeleteAsync(Guid.NewGuid()));
        await AssertReportedAsync(OpenTickerChangeSubject.CronTicker, OpenTickerChangeAction.Added, () => cron.AddBatchAsync(new List<CronTickerEntity> { Cron() }));
        await AssertReportedAsync(OpenTickerChangeSubject.CronTicker, OpenTickerChangeAction.Updated, () => cron.UpdateBatchAsync(new List<CronTickerEntity> { Cron() }));
        await AssertReportedAsync(OpenTickerChangeSubject.CronTicker, OpenTickerChangeAction.Removed, () => cron.DeleteBatchAsync(new List<Guid> { Guid.NewGuid() }));
    }

    [Fact]
    public async Task Removing_nothing_is_not_reported()
    {
        await ((ITimeTickerManager<TimeTickerEntity>)_manager).DeleteAsync(Guid.NewGuid());
        await ((ICronTickerManager<CronTickerEntity>)_manager).DeleteAsync(Guid.NewGuid());
        Assert.Empty(_changes);
    }

    [Fact]
    public async Task Run_progress_is_reported_with_its_details()
    {
        var runs = new InternalTickerManager<TimeTickerEntity, CronTickerEntity>(_store, Substitute.For<ITickerClock>(),
            new ChangeListenerNotificationSender(new[] { new Listener(_changes) }));
        var schedule = Guid.NewGuid();
        var context = new InternalFunctionContext { TickerId = Guid.NewGuid(), ParentId = schedule, FunctionName = Function, Type = TickerType.CronTickerOccurrence, Retries = 2 };
        await runs.SetTickersInProgress(new[] { context });
        context.Status = TickerStatus.Failed;
        context.ExecutedAt = DateTime.UtcNow;
        context.ElapsedTime = 42;
        context.RetryCount = 2;
        context.ExceptionDetails = "boom";
        await runs.UpdateTickerAsync(context);

        Assert.All(_changes, c => Assert.Equal((OpenTickerChangeSubject.CronTickerOccurrence, context.TickerId, schedule, Function), (c.Subject, c.Id, c.ParentId!.Value, c.Function)));
        Assert.Equal((TickerStatus.InProgress, null, null), (_changes[0].Status!.Value, _changes[0].ExecutedAt, _changes[0].ElapsedTime));
        var failed = _changes[1];
        Assert.Equal((TickerStatus.Failed, context.ExecutedAt, 42L, 2, 2, "boom"),
            (failed.Status!.Value, failed.ExecutedAt!.Value, failed.ElapsedTime!.Value, failed.RetryCount!.Value, failed.Retries!.Value, failed.ExceptionDetails));
    }

    [Fact]
    public async Task Every_step_of_a_new_chain_is_reported()
    {
        var root = Time();
        var step = Time();
        step.RunCondition = RunCondition.OnFailure;
        root.Children.Add(step);
        await ((ITimeTickerManager<TimeTickerEntity>)_manager).AddAsync(root);
        Assert.Equal(new[] { (root.Id, null, null), (step.Id, (Guid?)root.Id, (RunCondition?)RunCondition.OnFailure) },
            _changes.Select(c => (c.Id, c.ParentId, c.RunCondition)));
    }

    [Fact]
    public async Task A_job_that_starts_at_once_is_reported_as_started()
    {
        var job = Time();
        job.ExecutionTime = null;
        _dispatcher.IsEnabled.Returns(true);
        _store.AcquireImmediateTimeTickersAsync(Arg.Any<Guid[]>(), Arg.Any<CancellationToken>()).Returns(new[] { job });
        await ((ITimeTickerManager<TimeTickerEntity>)_manager).AddAsync(job);
        Assert.Equal(new TickerStatus?[] { TickerStatus.Idle, TickerStatus.InProgress }, _changes.Select(c => c.Status));
    }

    [Fact]
    public void AddOpenTicker_uses_registered_listeners()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddOpenTicker();
        services.AddSingleton<IOpenTickerChangeListener>(new Listener(_changes));
        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IOpenTickerNotificationHubSender>().AddTimeTickerNotifyAsync(Time());
        Assert.Equal(OpenTickerChangeSubject.TimeTicker, Assert.Single(_changes).Subject);
    }

    private async Task AssertReportedAsync(OpenTickerChangeSubject subject, OpenTickerChangeAction expected, Func<Task> action)
    {
        _changes.Clear();
        await action();
        var change = Assert.Single(_changes);
        Assert.Equal((subject, expected), (change.Subject, change.Action));
        Assert.NotEqual(Guid.Empty, change.Id);
        Assert.Equal(expected == OpenTickerChangeAction.Removed ? null : Function, change.Function);
    }

    private sealed class Listener(List<OpenTickerChange> changes) : IOpenTickerChangeListener
    {
        public void OnChanged(OpenTickerChange change) => changes.Add(change);
    }

    private sealed class FailingListener : IOpenTickerChangeListener
    {
        public void OnChanged(OpenTickerChange change) => throw new InvalidOperationException("listener failed");
    }
}
