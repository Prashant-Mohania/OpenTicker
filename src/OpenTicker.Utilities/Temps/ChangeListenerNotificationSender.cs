using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using OpenTicker.Utilities.Entities;
using OpenTicker.Utilities.Enums;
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

        public Task AddTimeTickerNotifyAsync(object timeTicker) => NotifyEntity(timeTicker, OpenTickerChangeAction.Added);
        public Task UpdateTimeTickerNotifyAsync(object timeTicker) => NotifyEntity(timeTicker, OpenTickerChangeAction.Updated);
        public Task RemoveTimeTickerNotifyAsync(Guid id) => NotifyRemoved(OpenTickerChangeSubject.TimeTicker, id);

        public Task CanceledTickerNotifyAsync(Guid id) => Notify(new OpenTickerChange
        {
            Subject = OpenTickerChangeSubject.TimeTicker,
            Action = OpenTickerChangeAction.Updated,
            Id = id,
            Status = TickerStatus.Cancelled
        });

        public Task UpdateTimeTickerFromInternalFunctionContext<TTimeTickerEntity>(InternalFunctionContext internalFunctionContext)
            where TTimeTickerEntity : TimeTickerEntity<TTimeTickerEntity>, new() => NotifyRun(internalFunctionContext);

        public Task AddCronTickerNotifyAsync(object cronTicker) => NotifyEntity(cronTicker, OpenTickerChangeAction.Added);
        public Task UpdateCronTickerNotifyAsync(object cronTicker) => NotifyEntity(cronTicker, OpenTickerChangeAction.Updated);
        public Task RemoveCronTickerNotifyAsync(Guid id) => NotifyRemoved(OpenTickerChangeSubject.CronTicker, id);
        public Task AddCronOccurrenceAsync(Guid groupId, object occurrence) => NotifyEntity(occurrence, OpenTickerChangeAction.Added);
        public Task UpdateCronOccurrenceAsync(Guid groupId, object occurrence) => NotifyEntity(occurrence, OpenTickerChangeAction.Updated);

        public Task UpdateCronOccurrenceFromInternalFunctionContext<TCronTickerEntity>(InternalFunctionContext internalFunctionContext)
            where TCronTickerEntity : CronTickerEntity, new() => NotifyRun(internalFunctionContext);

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

        private Task NotifyRemoved(OpenTickerChangeSubject subject, Guid id) =>
            Notify(new OpenTickerChange { Subject = subject, Action = OpenTickerChangeAction.Removed, Id = id });

        private Task NotifyEntity(object entity, OpenTickerChangeAction action)
        {
            if (_listeners.Length == 0)
                return Task.CompletedTask;

            foreach (var change in ((IChangeSource)entity).ToChanges(action))
                Notify(change);

            return Task.CompletedTask;
        }

        private Task NotifyRun(InternalFunctionContext context)
        {
            var ended = context.Status is not (TickerStatus.Idle or TickerStatus.Queued or TickerStatus.InProgress);
            return Notify(new OpenTickerChange
            {
                Subject = context.Type == TickerType.TimeTicker ? OpenTickerChangeSubject.TimeTicker : OpenTickerChangeSubject.CronTickerOccurrence,
                Action = OpenTickerChangeAction.Updated,
                Id = context.TickerId,
                ParentId = context.ParentId,
                Function = context.FunctionName,
                Status = context.Status,
                ExecutionTime = context.ExecutionTime == default ? null : context.ExecutionTime,
                ExecutedAt = ended && context.ExecutedAt != default ? context.ExecutedAt : null,
                ElapsedTime = ended ? context.ElapsedTime : null,
                RetryCount = context.RetryCount,
                Retries = context.Retries,
                ExceptionDetails = context.ExceptionDetails
            });
        }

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
