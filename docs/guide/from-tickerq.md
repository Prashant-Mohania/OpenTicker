# Moving from TickerQ

OpenTicker continues the open source line of TickerQ, so moving from TickerQ **8.3, 9.3 or 10.4** is mostly renaming.

1. Replace each `TickerQ` package with the `OpenTicker` one:

   | TickerQ | OpenTicker |
   |---|---|
   | `TickerQ` | `OpenTicker` |
   | `TickerQ.Utilities` | `OpenTicker.Utilities` |
   | `TickerQ.EntityFrameworkCore` | `OpenTicker.EntityFrameworkCore` |
   | `TickerQ.Caching.StackExchangeRedis` | `OpenTicker.Caching.StackExchangeRedis` |
   | `TickerQ.Instrumentation.OpenTelemetry` | `OpenTicker.Instrumentation.OpenTelemetry` |
   | `TickerQ.Dashboard` | None. Use [JobPilot](./monitoring#jobpilot). |

2. In your code, replace `TickerQ` with `OpenTicker` in namespaces, methods and types: `AddTickerQ()` becomes `AddOpenTicker()`, `UseTickerQ()` becomes `UseOpenTicker()`, and `TickerQDbContext` becomes `OpenTickerDbContext`.
3. Remove `AddDashboard()`.
4. Add an EF Core migration, and read it before you apply it.

Names without the "Q", such as `[TickerFunction]`, `TimeTickerEntity` and `ITimeTickerManager`, stay the same, and so does the `ticker` database schema.

::: warning Back up your database first
Try the move on a copy of your data before you do it in production.
:::

TickerQ 8.5, 9.5, 10.5, 11.5 and later are commercial. OpenTicker contains none of their code, and features added in them may be missing here.
