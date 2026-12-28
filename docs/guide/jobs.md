# Writing jobs

A job is a method marked with `[TickerFunction]`. Its name must be unique in your app, and it's how you refer to the job when you schedule it.

```csharp
[TickerFunction("Reports.Daily")]
public async Task DailyAsync(TickerFunctionContext context, CancellationToken cancellationToken)
{
    // your work
}
```

The rules:

- The method returns `Task`, `ValueTask` or nothing. An `async` job can't return `void`. In 1.0.0-preview.1, only `Task` compiles.
- The class and method are `public` or `internal`, and the class isn't abstract or nested.
- The parameters can be a `TickerFunctionContext`, a `TickerFunctionContext<T>` and a `CancellationToken`, or none.

## Dependencies

Each run gets its own dependency injection scope, and the constructor's parameters come from it:

```csharp
public class ReportJobs(AppDbContext db, ILogger<ReportJobs> logger)
{
    // ...
}
```

A service you forgot to register arrives as `null`. If the class has several constructors, mark the one to use with `[OpenTickerConstructor]`.

## Arguments

Take a `TickerFunctionContext<T>` to give the job arguments. They're stored as JSON.

```csharp
public record InvoiceRequest(string Number);

public class InvoiceJobs(ILogger<InvoiceJobs> logger)
{
    [TickerFunction("Invoices.Send")]
    public Task SendAsync(TickerFunctionContext<InvoiceRequest> context, CancellationToken cancellationToken)
    {
        logger.LogInformation("Sending invoice {Number}", context.Request.Number);
        return Task.CompletedTask;
    }
}
```

If the stored JSON doesn't fit the type, OpenTicker logs the problem and the job runs with `Request` set to `null`. [Scheduling](./scheduling#arguments) shows how to pass the arguments.

## What the context tells you

| Member | Meaning |
|---|---|
| `Id` | The time ticker or cron occurrence that's running |
| `ParentId` | The cron ticker it belongs to, or the previous job in a [chain](./chains) |
| `ScheduledFor` | When it was meant to run, in UTC |
| `IsDue` | `true` if it was picked up late |
| `RetryCount` | `0` on the first attempt, `1` on the first retry |
| `RequestCancellation()` | [Stops](./errors#stopping-a-job) this run |
| `CronOccurrenceOperations.SkipIfAlreadyRunning()` | Skips this run if the last one from the same schedule is still running on this server |

## Priority and concurrency

```csharp
[TickerFunction("Reports.Daily", "0 0 2 * * *", TickerTaskPriority.LongRunning, maxConcurrency: 1)]
```

- **Priority** is `High`, `Normal` (the default) or `Low`. `LongRunning` runs the job on its own thread, outside the limit on how many jobs run at once.
- **`maxConcurrency`** limits how many copies of this job run at once on each server. `0`, the default, means no limit.

## Names without typos

The generator also creates a `TickerFunctions` class in your project's root namespace, grouped by class and method, to use instead of a string:

```csharp
Function = TickerFunctions.InvoiceJobs.SendAsync
```

## Without attributes

You can register a job in `Program.cs` instead:

```csharp
builder.Services.MapTicker("Cache.Clear", (context, cancellationToken) =>
{
    // your work
    return Task.CompletedTask;
}).WithCron("0 */10 * * * *");
```

Or as a class that implements `ITickerFunction` or `ITickerFunction<T>`:

```csharp
public class SendInvoice : ITickerFunction<InvoiceRequest>
{
    public Task ExecuteAsync(TickerFunctionContext<InvoiceRequest> context, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}

builder.Services.MapTicker<SendInvoice, InvoiceRequest>()
    .WithMaxConcurrency(2)
    .WithPriority(TickerTaskPriority.High);
```

## Jobs in another project

If your jobs are in a class library that the app doesn't otherwise use at startup, load it so that its jobs are found:

```csharp
builder.Services.AddOpenTicker(options =>
    options.AddOpenTickerDiscovery([typeof(ReportJobs).Assembly]));
```

## Build errors

| Code | Problem |
|---|---|
| TQ001, TQ002 | The class or method isn't `public` or `internal` |
| TQ003 | The cron expression isn't valid |
| TQ004 | The job has no name |
| TQ005 | Two jobs have the same name |
| TQ006 | A warning: there are several constructors, and the first is used |
| TQ007, TQ008 | The class is abstract or nested |
| TQ009 | A parameter has a type that jobs can't take |
| TQ010 | More than one constructor has `[OpenTickerConstructor]` |
| TQ011 | `maxConcurrency` is negative |
| TQ012 | The method is `async void`. Return `Task` instead. |
