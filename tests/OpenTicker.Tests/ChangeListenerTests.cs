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
            new TickerExecutionContext(), Substitute.For<IOpenTickerDispatcher>());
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
        await AssertReportedAsync(OpenTickerChange.TimeTickers, () => time.AddAsync(Time()));
        await AssertReportedAsync(OpenTickerChange.TimeTickers, () => time.UpdateAsync(Time()));
        await AssertReportedAsync(OpenTickerChange.TimeTickers, () => time.DeleteAsync(Guid.NewGuid()));
        await AssertReportedAsync(OpenTickerChange.TimeTickers, () => time.AddBatchAsync(new List<TimeTickerEntity> { Time() }));
        await AssertReportedAsync(OpenTickerChange.TimeTickers, () => time.UpdateBatchAsync(new List<TimeTickerEntity> { Time() }));
        await AssertReportedAsync(OpenTickerChange.TimeTickers, () => time.DeleteBatchAsync(new List<Guid> { Guid.NewGuid() }));
    }

    [Fact]
    public async Task Every_change_to_a_cron_ticker_is_reported()
    {
        ICronTickerManager<CronTickerEntity> cron = _manager;
        _store.RemoveCronTickers(Arg.Any<Guid[]>(), Arg.Any<CancellationToken>()).Returns(1);

        await AssertReportedAsync(OpenTickerChange.CronTickers, () => cron.AddAsync(Cron()));
        await AssertReportedAsync(OpenTickerChange.CronTickers, () => cron.UpdateAsync(Cron()));
        await AssertReportedAsync(OpenTickerChange.CronTickers, () => cron.DeleteAsync(Guid.NewGuid()));
        await AssertReportedAsync(OpenTickerChange.CronTickers, () => cron.AddBatchAsync(new List<CronTickerEntity> { Cron() }));
        await AssertReportedAsync(OpenTickerChange.CronTickers, () => cron.UpdateBatchAsync(new List<CronTickerEntity> { Cron() }));
        await AssertReportedAsync(OpenTickerChange.CronTickers, () => cron.DeleteBatchAsync(new List<Guid> { Guid.NewGuid() }));
    }

    [Fact]
    public async Task Removing_nothing_is_not_reported()
    {
        await ((ITimeTickerManager<TimeTickerEntity>)_manager).DeleteAsync(Guid.NewGuid());
        await ((ICronTickerManager<CronTickerEntity>)_manager).DeleteAsync(Guid.NewGuid());
        Assert.Empty(_changes);
    }

    [Fact]
    public async Task Run_progress_is_reported()
    {
        var runs = new InternalTickerManager<TimeTickerEntity, CronTickerEntity>(_store, Substitute.For<ITickerClock>(),
            new ChangeListenerNotificationSender(new[] { new Listener(_changes) }));
        await runs.SetTickersInProgress(new[] { new InternalFunctionContext { TickerId = Guid.NewGuid(), Type = TickerType.CronTickerOccurrence } });
        await runs.UpdateTickerAsync(new InternalFunctionContext { TickerId = Guid.NewGuid(), Type = TickerType.TimeTicker });
        Assert.Equal(new[] { OpenTickerChange.CronTickers, OpenTickerChange.TimeTickers }, _changes);
    }

    [Fact]
    public void AddOpenTicker_uses_registered_listeners()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddOpenTicker();
        services.AddSingleton<IOpenTickerChangeListener>(new Listener(_changes));
        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IOpenTickerNotificationHubSender>().AddTimeTickerNotifyAsync(Guid.NewGuid());
        Assert.Equal(OpenTickerChange.TimeTickers, Assert.Single(_changes));
    }

    private async Task AssertReportedAsync(OpenTickerChange expected, Func<Task> action)
    {
        _changes.Clear();
        await action();
        Assert.Equal(expected, Assert.Single(_changes));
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
