using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("OpenTicker")]
[assembly: InternalsVisibleTo("OpenTicker.EntityFrameworkCore")]
[assembly: InternalsVisibleTo("OpenTicker.MongoDB")]
[assembly: InternalsVisibleTo("OpenTicker.Dashboard")]
[assembly: InternalsVisibleTo("OpenTicker.Tests")]
[assembly: InternalsVisibleTo("OpenTicker.Instrumentation.OpenTelemetry")]
[assembly: InternalsVisibleTo("OpenTicker.Caching.StackExchangeRedis")]
[assembly: InternalsVisibleTo("OpenTicker.EntityFrameworkCore.Tests")]
[assembly: InternalsVisibleTo("OpenTicker.Caching.StackExchangeRedis.Tests")]
[assembly: InternalsVisibleTo("OpenTicker.MongoDB.Tests")]
// To be testable using NSubsitute
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]