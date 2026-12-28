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
