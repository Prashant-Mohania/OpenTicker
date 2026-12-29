using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using OpenTicker.Utilities.Entities;
using OpenTicker.Utilities.Interfaces;
using OpenTicker.Utilities.Models;

namespace OpenTicker.Utilities.Temps
{
    /// <summary>Passes ticker changes on to every <see cref="IOpenTickerChangeListener"/>. Everything else is ignored.</summary>
    internal class ChangeListenerNotificationSender : IOpenTickerNotificationHubSender
    {
        private readonly IOpenTickerChangeListener[] _listeners;
        private readonly ILogger<ChangeListenerNotificationSender> _logger;

        public ChangeListenerNotificationSender(IEnumerable<IOpenTickerChangeListener> listeners, ILogger<ChangeListenerNotificationSender> logger = null)
        {
            _listeners = listeners.ToArray();
            _logger = logger;
        }

        public Task AddTimeTickerNotifyAsync(Guid id) => Notify(OpenTickerChange.TimeTickers);
        public Task AddTimeTickersBatchNotifyAsync() => Notify(OpenTickerChange.TimeTickers);
        public Task UpdateTimeTickerNotifyAsync(object timeTicker) => Notify(OpenTickerChange.TimeTickers);
        public Task RemoveTimeTickerNotifyAsync(Guid id) => Notify(OpenTickerChange.TimeTickers);
        public Task CanceledTickerNotifyAsync(Guid id) => Notify(OpenTickerChange.TimeTickers);

        public Task UpdateTimeTickerFromInternalFunctionContext<TTimeTickerEntity>(InternalFunctionContext internalFunctionContext)
            where TTimeTickerEntity : TimeTickerEntity<TTimeTickerEntity>, new() => Notify(OpenTickerChange.TimeTickers);

        public Task AddCronTickerNotifyAsync(object cronTicker) => Notify(OpenTickerChange.CronTickers);
        public Task UpdateCronTickerNotifyAsync(object cronTicker) => Notify(OpenTickerChange.CronTickers);
        public Task RemoveCronTickerNotifyAsync(Guid id) => Notify(OpenTickerChange.CronTickers);
        public Task AddCronOccurrenceAsync(Guid groupId, object occurrence) => Notify(OpenTickerChange.CronTickers);
        public Task UpdateCronOccurrenceAsync(Guid groupId, object occurrence) => Notify(OpenTickerChange.CronTickers);

        public Task UpdateCronOccurrenceFromInternalFunctionContext<TCronTickerEntity>(InternalFunctionContext internalFunctionContext)
            where TCronTickerEntity : CronTickerEntity, new() => Notify(OpenTickerChange.CronTickers);

        public void UpdateActiveThreads(string activeThreads)
        {
        }

        public void UpdateNextOccurrence(DateTime? nextOccurrence)
        {
        }

        public void UpdateHostStatus(bool active)
        {
        }

        public void UpdateHostException(string exceptionMessage)
        {
        }

        public Task UpdateNodeHeartBeatAsync(JsonElement nodeHeartBeat) => Task.CompletedTask;

        private Task Notify(OpenTickerChange change)
        {
            foreach (var listener in _listeners)
            {
                try
                {
                    listener.OnChanged(change);
                }
                catch (Exception e)
                {
                    // A listener must never fail the job or the call that caused the change.
                    _logger?.LogWarning(e, "{Listener} failed to handle a ticker change", listener.GetType().Name);
                }
            }

            return Task.CompletedTask;
        }
    }
}
