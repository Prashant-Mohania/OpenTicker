# Chains

A chain starts follow-up jobs when a job ends. The first job can have up to five children, and each child up to five children of its own. That's three levels, and it's the limit.

```csharp
using OpenTicker.Utilities.Entities;
using OpenTicker.Utilities.Enums;
using OpenTicker.Utilities.Managers;

TimeTickerEntity chain = FluentChainTickerBuilder<TimeTickerEntity>
    .BeginWith(job => job
        .SetFunction("Invoices.Create")
        .SetExecutionTime(DateTime.UtcNow.AddMinutes(1)))
    .WithFirstChild(job => job
        .SetFunction("Invoices.Send")
        .SetRunCondition(RunCondition.OnSuccess)
        .SetRetries(2, 30, 60))
        .WithFirstGrandChild(job => job
            .SetFunction("Invoices.Archive")
            .SetRunCondition(RunCondition.OnSuccess))
    .WithSecondChild(job => job
        .SetFunction("Alerts.InvoiceFailed")
        .SetRunCondition(RunCondition.OnFailure));

var result = await tickers.AddAsync(chain);
```

Every step can have its own arguments with `SetRequest(...)`.

## When a child runs

| `RunCondition` | Runs when the job before it… |
|---|---|
| `OnSuccess` | succeeded |
| `OnFailure` | failed, after its retries |
| `OnCancelled` | was stopped |
| `OnFailureOrCancelled` | failed or was stopped |
| `OnAnyCompletedStatus` | ended in any of these ways. This is the default. |
| `InProgress` | starts, so both run at the same time |

A child whose condition isn't met is marked `Skipped`, and so is everything below it.

## Things to know

- **Don't give children an execution time.** They start when the job before them ends.
- **Check the names of the children yourself.** `AddAsync` checks only the first job's name, and a child whose job doesn't exist never runs.
- **Only one-off jobs can be chained.** To start a chain on a schedule, add it from inside a cron job.
