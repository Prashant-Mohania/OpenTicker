# Contributing to OpenTicker

Open an issue before a large change. Keep each pull request to one change, and add tests for new behaviour.

## Never copy from commercial TickerQ

OpenTicker was forked from TickerQ commit `3acd0f31`. TickerQ's main branch from commit `13a9b544` (19 October 2026), and versions 8.5.0, 9.5.0, 10.5.0, 11.5.0 and later, are under a commercial license even though their source is public. Do not copy, adapt or translate anything from them, and do not point a coding assistant at them.

## Build and test

You need the .NET 10 SDK, the .NET 8 and 9 runtimes (add `-f net10.0` to test on one version), Node.js for the dashboard, and Docker for the MongoDB tests.

```bash
(cd src/OpenTicker.Dashboard/wwwroot && npm ci && npm run build)
dotnet build OpenTicker.slnx -c Release
dotnet test OpenTicker.slnx -c Release --no-build
```

## License

Contributions are licensed under both [MIT](LICENSE-MIT) and [Apache-2.0](LICENSE-APACHE), and users may pick either. There is no contributor license agreement.
