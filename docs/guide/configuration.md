# Configuration

Everything is set in `AddOpenTicker`:

```csharp
builder.Services.AddOpenTicker(options =>
{
    options.ConfigureScheduler(scheduler =>
    {
        scheduler.MaxConcurrency = 8;
        scheduler.SchedulerTimeZone = TimeZoneInfo.Utc;
    });
});
```

## Scheduler

Set these in `ConfigureScheduler`.

| Option | Default | What it does |
|---|---|---|
| `MaxConcurrency` | Number of processors | How many jobs run at once on this server, not counting `LongRunning` ones |
| `SchedulerTimeZone` | The server's | [Time zone](./scheduling#time-zones) for cron expressions |
| `NodeIdentifier` | The machine's name | This server's name. It must be [different on every server](./several-servers). |
| `FallbackIntervalChecker` | 30 seconds | How often to look for jobs that missed their time |
| `MinPollingInterval` | 1 second | The shortest wait between two checks of the database |
| `IdleWorkerTimeOut` | 1 minute | How long an idle worker thread is kept |

## Options

Call these on `options`.

| Method | What it does |
|---|---|
| `AddOperationalStore(…)` | Chooses the [storage](./storage) |
| `SetExceptionHandler<T>()` | [Handles errors](./errors#handle-errors-in-one-place) in one place |
| `ConfigureRequestJsonOptions(…)` | Changes how job arguments are read and written as JSON |
| `WithJsonContext(…)` | Uses a source-generated JSON context for arguments, for Native AOT and trimming |
| `UseGZipCompression()` | Compresses stored arguments. Arguments stored without it can't be read once it's on. |
| `SkipStaleCronOccurrencesOnStartup(…)` | Skips scheduled runs that were missed while the app was down, instead of running them late |
| `IgnoreSeedDefinedCronTickers()` | Doesn't store the schedules defined in code |
| `DisableBackgroundServices()` | Adds jobs without running them |
| `UseTickerSeeder(…)` | Adds jobs from code on **every** start. With a database, it adds them again each time, so prefer a cron expression in the attribute. |

## Add jobs in one app, run them in another

A web app can add jobs that a separate worker runs. Point both at the same database, and in the web app call:

```csharp
options.DisableBackgroundServices();
```

Both apps need the job methods in their code, because `AddAsync` refuses a name that it doesn't know. A shared class library works well.

## Start by hand

```csharp
using OpenTicker.Utilities.Enums;

app.UseOpenTicker(OpenTickerStartMode.Manual);
```

Nothing runs until you call `StartAsync()` on `IOpenTickerHostScheduler`. The same service has `StopAsync()` and `IsRunning`.
