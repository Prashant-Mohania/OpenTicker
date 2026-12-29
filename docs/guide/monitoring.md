# Dashboard and tracing

## JobPilot

OpenTicker has no dashboard of its own. Use [JobPilot](https://prashant-mohania.github.io/JobPilot/), a separate open source project that adds a dashboard and a REST API to your app. You can watch, run, pause, retry and stop jobs, and only people an admin adds can sign in.

```csharp
builder.Services.AddJobPilot(builder.Configuration)
    .UseSqliteStorage("Data Source=jobpilot.db")
    .AddOpenTickerProvider();

app.UseJobPilot();   // dashboard at /jobpilot
```

It needs the [Entity Framework Core storage](./storage#entity-framework-core). JobPilot's [getting started guide](https://prashant-mohania.github.io/JobPilot/guide/getting-started) has every step.

## React to changes

To keep a dashboard of your own current without reading the database, register a listener. OpenTicker calls it when jobs are added, updated or removed, and when a run is queued, starts, retries or ends. It needs 1.0.0-preview.2 or later.

```csharp
using OpenTicker.Utilities.Interfaces;

builder.Services.AddSingleton<IOpenTickerChangeListener, MyListener>();

public class MyListener : IOpenTickerChangeListener
{
    public void OnChanged(OpenTickerChange change)
    {
        // Return at once: this runs on the thread that made the change.
        // For example: CronTickerOccurrence Updated, Reports.Daily, Done, 420 ms
    }
}
```

`OpenTickerChange` says what changed (`Subject`, `Action`, `Id`, `ParentId`) and, except for a removed job, the function, status, times, tries and error. For a new step of a chain, `RunCondition` says when it runs. Job arguments are never included. An error text can hold private data, so check before you send it to other servers.

Only changes made on this server are reported. For several servers, pass them on yourself, for example through Redis.

## OpenTelemetry

```bash
dotnet add package OpenTicker.Instrumentation.OpenTelemetry --prerelease
dotnet add package OpenTelemetry.Exporter.Console
```

```csharp
using OpenTelemetry.Trace;
using OpenTicker.Instrumentation.OpenTelemetry;

builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing
        .AddSource("OpenTicker")
        .AddConsoleExporter());

builder.Services.AddOpenTicker(options => options.AddOpenTelemetryInstrumentation());
```

Each run is a span named `openticker.job.execute.timeticker` or `openticker.job.execute.crontickeroccurrence`. Useful tags are `openticker.job.id`, `openticker.job.function`, `openticker.job.machine`, `openticker.job.current_attempt` and `openticker.job.final_status`.

## Logs

Without any setup, OpenTicker logs through `ILogger` when a job starts, ends, fails or is retried. To see less, raise the level for `OpenTicker`:

```json
{ "Logging": { "LogLevel": { "OpenTicker": "Warning" } } }
```
