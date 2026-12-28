using System;
using OpenTicker.Utilities;
using OpenTicker.Utilities.Entities;

namespace OpenTicker.MongoDB.DependencyInjection
{
    public static class ServiceExtension
    {
        /// <summary>
        /// Registers the MongoDB persistence provider for OpenTicker. Call this from
        /// inside <c>AddOpenTicker(options =&gt; ...)</c>.
        /// </summary>
        public static TickerOptionsBuilder<TimeTickerEntity, CronTickerEntity> AddOperationalStore(
            this TickerOptionsBuilder<TimeTickerEntity, CronTickerEntity> tickerConfiguration,
            Action<OpenTickerMongoOptionBuilder<TimeTickerEntity, CronTickerEntity>> mongoConfiguration = null)
            => AddOperationalStore<TimeTickerEntity, CronTickerEntity>(tickerConfiguration, mongoConfiguration);

        public static TickerOptionsBuilder<TTimeTicker, TCronTicker> AddOperationalStore<TTimeTicker, TCronTicker>(
            this TickerOptionsBuilder<TTimeTicker, TCronTicker> tickerConfiguration,
            Action<OpenTickerMongoOptionBuilder<TTimeTicker, TCronTicker>> mongoConfiguration = null)
            where TTimeTicker : TimeTickerEntity<TTimeTicker>, new()
            where TCronTicker : CronTickerEntity, new()
        {
            var optionBuilder = new OpenTickerMongoOptionBuilder<TTimeTicker, TCronTicker>();
            mongoConfiguration?.Invoke(optionBuilder);

            if (optionBuilder.ConfigureServices is null)
                throw new InvalidOperationException(
                    "OpenTicker.MongoDB: you must call UseOpenTickerMongoClient(...) or UseExistingMongoClient(...) on the option builder.");

            tickerConfiguration.ExternalProviderConfigServiceAction += optionBuilder.ConfigureServices;
            return tickerConfiguration;
        }
    }
}
