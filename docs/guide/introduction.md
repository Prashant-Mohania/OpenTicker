# What is OpenTicker?

OpenTicker runs background jobs inside your .NET app. You mark a method as a job, and OpenTicker runs it now, at a set time or on a cron schedule. Jobs live in a database you choose, so they survive a restart and can be shared by several servers.

::: warning Preview
OpenTicker is a preview, and its API can still change before 1.0.0. Its packages are on [NuGet](https://www.nuget.org/packages/OpenTicker); add `--prerelease` when you install them.
:::

## The two kinds of job

| | Time ticker | Cron ticker |
|---|---|---|
| Runs | Once, now or at a set time | Again and again, on a cron schedule |
| Entity | `TimeTickerEntity` | `CronTickerEntity` |
| Manager | `ITimeTickerManager<TimeTickerEntity>` | `ICronTickerManager<CronTickerEntity>` |
| Run history | The ticker itself | One occurrence for each run |

Both run **ticker functions**: methods you mark with `[TickerFunction]`.

## Packages

| Package | What it does |
|---|---|
| `OpenTicker` | The scheduler and the source generator. Always needed. |
| `OpenTicker.Utilities` | Shared types and interfaces. Comes with `OpenTicker`. |
| `OpenTicker.EntityFrameworkCore` | Storage in PostgreSQL, SQL Server, SQLite or MySQL |
| `OpenTicker.MongoDB` | Storage in MongoDB |
| `OpenTicker.Caching.StackExchangeRedis` | Storage in Redis, and finding servers that have stopped |
| `OpenTicker.Instrumentation.OpenTelemetry` | Traces for OpenTelemetry |

They support .NET 8, 9 and 10. Use the same version of every package.

## Where it comes from

OpenTicker is a fork of [TickerQ](https://github.com/Arcenox-co/TickerQ), taken from its source while it was MIT OR Apache-2.0. Later TickerQ versions are commercial. OpenTicker isn't affiliated with Arcenox LLC, and its [NOTICE](https://github.com/Prashant-Mohania/OpenTicker/blob/main/NOTICE) file says where the code comes from.
