# Scheduling

## Run a job once

Inject `ITimeTickerManager<TimeTickerEntity>`:

```csharp
var result = await tickers.AddAsync(new TimeTickerEntity
{
    Function = "Invoices.Send",
    ExecutionTime = DateTime.UtcNow.AddHours(1),
    Description = "Invoice A-1001"
});
```

Leave out `ExecutionTime` to run the job right away. A time whose `Kind` is `Unspecified` is read in the [scheduler's time zone](#time-zones).

**Check `result.IsSucceeded`.** The managers don't throw when a job can't be added, for example because no job has that name. The reason is in `result.Exception`.

## Arguments

```csharp
var result = await tickers.AddAsync(new TimeTickerEntity
{
    Function = "Invoices.Send",
    Request = TickerHelper.CreateTickerRequest(new InvoiceRequest("A-1001"))
});
```

`TickerHelper` is in the `OpenTicker.Utilities` namespace. For a job class registered with `MapTicker`, there's a shorter form:

```csharp
await tickers.AddAsync<SendInvoice, InvoiceRequest>(DateTime.UtcNow.AddHours(1), new InvoiceRequest("A-1001"));
```

## Run a job on a schedule

Put a cron expression in the attribute:

```csharp
[TickerFunction("Reports.Nightly", "0 0 2 * * *")]
public Task NightlyAsync(CancellationToken cancellationToken) => Task.CompletedTask;
```

OpenTicker stores the schedule when the app starts. If you change the expression in code, the next start updates it. If you remove the job from your code, the next start deletes its schedule and that schedule's history.

Or add a schedule while the app is running, with `ICronTickerManager<CronTickerEntity>`:

```csharp
var result = await crons.AddAsync(new CronTickerEntity
{
    Function = "Invoices.Send",
    Expression = "0 0 9 * * 1",
    Request = TickerHelper.CreateTickerRequest(new InvoiceRequest("weekly"))
});
```

Set `IsEnabled` to `false` and call `UpdateAsync` to pause a schedule.

### Cron expressions

Expressions have six fields, **seconds first**:

```
┌ second (0-59)
│ ┌ minute (0-59)
│ │ ┌ hour (0-23)
│ │ │ ┌ day of the month (1-31)
│ │ │ │ ┌ month (1-12)
│ │ │ │ │ ┌ day of the week (0-6, Sunday is 0)
0 0 2 * * *
```

| Expression | Runs |
|---|---|
| `0 */5 * * * *` | Every 5 minutes |
| `0 0 2 * * *` | Every day at 02:00 |
| `0 30 8 * * 1-5` | Monday to Friday at 08:30 |
| `0 0 0 1 * *` | On the first of every month |

In the attribute and in `WithCron`, you can leave out the seconds. `ICronTickerManager` needs all six fields.

### Schedules from configuration

Put a configuration key between percent signs:

```csharp
[TickerFunction("Reports.Nightly", "%Jobs:NightlyCron%")]
```

```json
{ "Jobs": { "NightlyCron": "0 0 2 * * *" } }
```

Here, too, use all six fields.

## Change or remove a job

Both managers have `UpdateAsync` and `DeleteAsync`, and `AddBatchAsync`, `UpdateBatchAsync` and `DeleteBatchAsync` for several at once:

```csharp
await tickers.DeleteAsync(id);
```

## Time zones

Cron expressions use the server's time zone unless you choose one:

```csharp
builder.Services.AddOpenTicker(options =>
    options.ConfigureScheduler(scheduler =>
        scheduler.SchedulerTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata")));
```

Set this if your servers could be in different time zones. A time that the clocks skip in spring doesn't run that day.
