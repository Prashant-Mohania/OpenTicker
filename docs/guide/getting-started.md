# Getting started

This adds OpenTicker to an ASP.NET Core app, runs one job, and then stores jobs in SQLite.

## 1. Get the packages

The packages aren't on NuGet yet, so build them yourself. You need the .NET 10 SDK.

```bash
git clone https://github.com/Prashant-Mohania/OpenTicker.git
cd OpenTicker
dotnet build OpenTicker.slnx -c Release
dotnet pack OpenTicker.slnx -c Release --no-build -o packages
dotnet nuget add source "$PWD/packages" --name openticker-local
```

These commands work in Bash and in PowerShell. Then, in your app's folder:

```bash
dotnet add package OpenTicker --prerelease
```

## 2. Register OpenTicker

```csharp
using OpenTicker.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenTicker();

var app = builder.Build();

app.UseOpenTicker();   // without this, no jobs run

app.Run();
```

`UseOpenTicker()` works on any `IHost`, so a worker service or console app is set up the same way.

## 3. Write a job

```csharp
using OpenTicker.Utilities.Base;

public class GreetingJobs(ILogger<GreetingJobs> logger)
{
    [TickerFunction("Greeting.Hello")]
    public Task HelloAsync(TickerFunctionContext context, CancellationToken cancellationToken)
    {
        logger.LogInformation("Hello from job {Id}", context.Id);
        return Task.CompletedTask;
    }
}
```

You don't register the class anywhere. The source generator finds it when you build.

## 4. Schedule it

Add an endpoint before `app.Run()`:

```csharp
app.MapPost("/hello", async (ITimeTickerManager<TimeTickerEntity> tickers) =>
{
    var result = await tickers.AddAsync(new TimeTickerEntity
    {
        Function = "Greeting.Hello",
        ExecutionTime = DateTime.UtcNow.AddSeconds(5)
    });

    return result.IsSucceeded
        ? Results.Ok(result.Result.Id)
        : Results.Problem(result.Exception.Message);
});
```

It needs these at the top of the file:

```csharp
using OpenTicker.Utilities.Entities;
using OpenTicker.Utilities.Interfaces.Managers;
```

Send a `POST` to `/hello`, and the message appears in the log five seconds later.

## 5. Keep jobs in a database

So far, jobs are kept in memory and are lost when the app stops. To keep them, follow [Storage](./storage#entity-framework-core).

## Next

- [Writing jobs](./jobs): arguments, dependencies, priority and concurrency
- [Scheduling](./scheduling): cron schedules and time zones
- [Dashboard and tracing](./monitoring): see your jobs in JobPilot
