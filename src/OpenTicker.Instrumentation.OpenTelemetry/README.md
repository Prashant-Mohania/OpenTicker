# OpenTicker.Instrumentation.OpenTelemetry

OpenTelemetry instrumentation package for OpenTicker job scheduler with distributed tracing support.

## Features

- **Distributed Tracing**: Full OpenTelemetry activity/span creation for job execution lifecycle
- **Structured Logging**: Rich logging with job context through ILogger integration
- **Parent-Child Relationships**: Maintains trace relationships between parent and child jobs
- **Retry Tracking**: Tracks retry attempts with detailed context
- **Performance Metrics**: Comprehensive execution time and outcome tracking
- **Error Tracking**: Detailed exception and cancellation tracking
- **Caller Information**: Automatic detection of where jobs are enqueued from

## Installation

```bash
dotnet add package OpenTicker.Instrumentation.OpenTelemetry
```

## Usage

### Basic Setup

```csharp
using OpenTicker.Instrumentation.OpenTelemetry;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

// Configure OpenTelemetry with OpenTicker ActivitySource
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing =>
    {
        tracing.AddSource("OpenTicker") // Add OpenTicker ActivitySource
               .AddConsoleExporter()
               .AddJaegerExporter();
    });

// Add OpenTicker with OpenTelemetry instrumentation
builder.Services.AddOpenTicker<MyTimeTicker, MyCronTicker>(options => { })
    .AddOperationalStore(ef => { })
    .AddOpenTelemetryInstrumentation(); // 👈 Enable tracing

var app = builder.Build();
app.Run();
```

### With Jaeger

```csharp
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing =>
    {
        tracing.AddOpenTickerInstrumentation()
               .AddJaegerExporter(options =>
               {
                   options.Endpoint = new Uri("http://localhost:14268/api/traces");
               });
    });
```

### With Application Insights

```csharp
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing =>
    {
        tracing.AddOpenTickerInstrumentation()
               .AddAzureMonitorTraceExporter();
    });
```

## Trace Structure

### Job Execution Activities
```
openticker.job.execute.timeticker (main job execution span)
├── openticker.job.enqueued (when job starts execution)
├── openticker.job.completed (on successful completion)
├── openticker.job.failed (on failure)
├── openticker.job.cancelled (on cancellation)
├── openticker.job.skipped (when skipped)
├── openticker.seeding.started (for data seeding)
└── openticker.seeding.completed (seeding completion)
```

### Tags Added to Activities

| Tag | Description | Example |
|-----|-------------|---------|
| `openticker.job.id` | Unique job identifier | `123e4567-e89b-12d3-a456-426614174000` |
| `openticker.job.type` | Type of ticker | `TimeTicker`, `CronTicker` |
| `openticker.job.function` | Function name being executed | `ProcessEmails` |
| `openticker.job.priority` | Job priority | `Normal`, `High`, `LongRunning` |
| `openticker.job.machine` | Machine executing the job | `web-server-01` |
| `openticker.job.parent_id` | Parent job ID (for child jobs) | `parent-job-guid` |
| `openticker.job.enqueued_from` | Where the job was enqueued from | `UserController.CreateUser (Program.cs:42)` |
| `openticker.job.is_due` | Whether the job was due | `true`, `false` |
| `openticker.job.is_child` | Whether this is a child job | `true`, `false` |
| `openticker.job.retries` | Maximum retry attempts | `3` |
| `openticker.job.current_attempt` | Current retry attempt | `1`, `2`, `3` |
| `openticker.job.final_status` | Final execution status | `Done`, `Failed`, `Cancelled`, `Skipped` |
| `openticker.job.final_retry_count` | Final retry count reached | `2` |
| `openticker.job.execution_time_ms` | Execution time in milliseconds | `1250` |
| `openticker.job.success` | Whether execution was successful | `true`, `false` |
| `openticker.job.error_type` | Exception type for failures | `SqlException`, `TimeoutException` |
| `openticker.job.error_message` | Error message | `Connection timeout` |
| `openticker.job.error_stack_trace` | Full stack trace | `at MyService.ProcessData()...` |
| `openticker.job.cancellation_reason` | Reason for cancellation | `Task was cancelled` |
| `openticker.job.skip_reason` | Reason for skipping | `Another instance is already running` |

## Logging Output

The instrumentation provides structured logging for all job events:

```
[INF] OpenTicker Job enqueued: TimeTicker - ProcessEmails (123e4567-e89b-12d3-a456-426614174000) from ExecutionTaskHandler
[INF] OpenTicker Job completed: ProcessEmails (123e4567-e89b-12d3-a456-426614174000) in 1250ms - Success: True
[ERR] OpenTicker Job failed: ProcessEmails (123e4567-e89b-12d3-a456-426614174000) - Retry 1 - Connection timeout
[INF] OpenTicker Job completed: ProcessEmails (123e4567-e89b-12d3-a456-426614174000) in 2500ms - Success: False
[WRN] OpenTicker Job cancelled: ProcessEmails (123e4567-e89b-12d3-a456-426614174000) - Task was cancelled
[INF] OpenTicker Job skipped: ProcessEmails (123e4567-e89b-12d3-a456-426614174000) - Another CronOccurrence is already running!
[INF] OpenTicker start seeding data: TimeTicker (production-node-01)
[INF] OpenTicker completed seeding data: TimeTicker (production-node-01)
```

## Integration with Logging Frameworks

This package works seamlessly with any logging framework that integrates with `ILogger`:

### Serilog
```csharp
builder.Host.UseSerilog((context, config) =>
{
    config.WriteTo.Console()
          .WriteTo.File("logs/openticker-.txt", rollingInterval: RollingInterval.Day)
          .Enrich.FromLogContext();
});
```

### NLog
```csharp
builder.Logging.ClearProviders();
builder.Logging.AddNLog();
```

## Performance Impact

- **Minimal Overhead**: Activities are only created when OpenTelemetry listeners are active
- **Efficient Logging**: Uses structured logging with minimal string allocations
- **Conditional Tracing**: No performance impact when tracing is disabled

## Requirements

- .NET 8.0 or later
- OpenTelemetry 1.15.3 or later
- OpenTicker.Utilities (automatically included)
