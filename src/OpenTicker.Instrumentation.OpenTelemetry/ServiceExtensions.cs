using Microsoft.Extensions.DependencyInjection;
using OpenTicker.Utilities;
using OpenTicker.Utilities.Entities;
using OpenTicker.Utilities.Instrumentation;

namespace OpenTicker.Instrumentation.OpenTelemetry
{
    public static class ServiceExtensions
    {
        /// <summary>
        /// Adds OpenTelemetry instrumentation with activity tracing for OpenTicker jobs.
        /// Also includes standard logging through ILogger.
        /// </summary>
        public static TickerOptionsBuilder<TTimeTicker, TCronTicker> AddOpenTelemetryInstrumentation<TTimeTicker, TCronTicker>(
            this TickerOptionsBuilder<TTimeTicker, TCronTicker> tickerConfiguration)
            where TTimeTicker : TimeTickerEntity<TTimeTicker>, new()
            where TCronTicker : CronTickerEntity, new()
        {
            tickerConfiguration.ExternalProviderConfigServiceAction += services =>
            {
                // Replace any existing instrumentation with OpenTelemetry version
                services.AddSingleton<IOpenTickerInstrumentation, OpenTelemetryInstrumentation>();
            };

            return tickerConfiguration;
        }
    }
}
