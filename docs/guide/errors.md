# Retries, errors and stopping

## Statuses

| Status | Meaning |
|---|---|
| `Idle` | Waiting for its time |
| `Queued` | Picked up by a server and about to run |
| `InProgress` | Running, or waiting to retry |
| `Done` | Finished on time |
| `DueDone` | Finished, but was picked up late |
| `Failed` | Threw an exception, and no retries are left |
| `Cancelled` | Stopped while running |
| `Skipped` | Didn't run, for example because its [chain](./chains) condition wasn't met |

## Retries

A job isn't retried unless you ask for it when you schedule it:

```csharp
await tickers.AddAsync(new TimeTickerEntity
{
    Function = "Invoices.Send",
    Retries = 3,
    RetryIntervals = [30, 60, 300]   // seconds
});
```

This tries four times in all: once, and then after 30 seconds, 1 minute and 5 minutes. If there are fewer intervals than retries, the last one repeats. With none, OpenTicker waits 30 seconds each time. `CronTickerEntity` has the same two properties.

Only the last error is kept, in `ExceptionMessage`.

## Handle errors in one place

```csharp
using OpenTicker.Utilities.Enums;
using OpenTicker.Utilities.Interfaces;

public class JobErrors(ILogger<JobErrors> logger) : ITickerExceptionHandler
{
    public Task HandleExceptionAsync(Exception exception, Guid tickerId, TickerType tickerType)
    {
        logger.LogError(exception, "Job {Id} failed", tickerId);
        return Task.CompletedTask;
    }

    public Task HandleCanceledExceptionAsync(Exception exception, Guid tickerId, TickerType tickerType)
        => Task.CompletedTask;
}

builder.Services.AddOpenTicker(options => options.SetExceptionHandler<JobErrors>());
```

It's called after every failed attempt, including those that will be retried. It's a singleton, so it can't take scoped services such as a `DbContext` in its constructor.

## Stopping a job

Stopping cancels the job's `CancellationToken`, so pass that token to everything you call.

- From inside the job, call `context.RequestCancellation()`.
- From elsewhere, call `TickerCancellationTokenManager.RequestTickerCancellationById(id)`. It returns `false` if that job isn't running **on this server**.

::: warning ThrowIfCancellationRequested counts as a failure
A run is marked `Cancelled` only when it ends with a `TaskCanceledException`, which is what `Task.Delay` and most async calls throw. `cancellationToken.ThrowIfCancellationRequested()` throws a plain `OperationCanceledException`, so with no retries left the run is marked `Failed`. Until that changes, throw `new TaskCanceledException()` yourself when you check the token by hand.
:::
