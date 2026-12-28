# OpenTicker

An open source background job scheduler for .NET, with compile-time job registration, one-off and cron jobs, and your own database.

OpenTicker is a fork of [TickerQ](https://github.com/Arcenox-co/TickerQ), taken from its source while it was MIT OR Apache-2.0. It is not affiliated with Arcenox LLC. See [NOTICE](https://github.com/Prashant-Mohania/OpenTicker/blob/main/NOTICE).

<<<<<<< Updated upstream
> **Preview.** The API can still change before 1.0.0.
=======
**[Read the documentation](https://prashant-mohania.github.io/OpenTicker/)**

> **Preview.** No packages are published yet.
>>>>>>> Stashed changes

## Quick Start

```bash
dotnet add package OpenTicker --prerelease
```

### 1. Register services

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenTicker();

var app = builder.Build();
app.UseOpenTicker();
app.Run();
```

### 2. Create a job

```csharp
using OpenTicker.Utilities.Base;

public class MyJobs
{
    [TickerFunction("HelloWorld")]
    public async Task HelloWorld(
        TickerFunctionContext context,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"Hello from OpenTicker! Job ID: {context.Id}");
    }
}
```

### 3. Schedule it

```csharp
public class MyService(ITimeTickerManager<TimeTickerEntity> manager)
{
    public async Task Schedule()
    {
        await manager.AddAsync(new TimeTickerEntity
        {
            Function = "HelloWorld",
            ExecutionTime = DateTime.UtcNow.AddSeconds(10)
        });
    }
}
```

## Packages

| Package | What it does |
|---|---|
| `OpenTicker` | Scheduler engine and source generator |
| `OpenTicker.Utilities` | Shared types, entities and interfaces |
| `OpenTicker.EntityFrameworkCore` | Storage in PostgreSQL, SQL Server, SQLite or MySQL |
| `OpenTicker.Caching.StackExchangeRedis` | Redis storage and coordination between nodes |
| `OpenTicker.MongoDB` | MongoDB storage |
| `OpenTicker.Instrumentation.OpenTelemetry` | OpenTelemetry tracing |

The packages support .NET 8, 9 and 10. Use the same version of every package.

## Dashboard

OpenTicker has no dashboard of its own. Use [JobPilot](https://github.com/Prashant-Mohania/JobPilot), an open source dashboard and REST API with sign-in, roles and run history. Its [OpenTicker guide](https://github.com/Prashant-Mohania/JobPilot/blob/main/docs/guide/openticker.md) shows how to add it.

## Moving from TickerQ 8.3, 9.3 or 10.4

Replace the `TickerQ` packages with their `OpenTicker` counterparts, and `TickerQ` with `OpenTicker` in namespaces and in calls such as `AddTickerQ()`. Types such as `TickerFunction` and `TimeTickerEntity` keep their names, and the database schema is still `ticker`. TickerQ's built-in dashboard isn't included, so replace `AddDashboard()` with JobPilot.

## License

[MIT](https://github.com/Prashant-Mohania/OpenTicker/blob/main/LICENSE-MIT) or [Apache-2.0](https://github.com/Prashant-Mohania/OpenTicker/blob/main/LICENSE-APACHE), at your choice. [NOTICE](https://github.com/Prashant-Mohania/OpenTicker/blob/main/NOTICE) says where the code comes from.
