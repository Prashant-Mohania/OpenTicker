using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using OpenTicker.Utilities.Entities.BaseEntity;
using OpenTicker.Utilities.Enums;
using OpenTicker.Utilities.Interfaces;

namespace OpenTicker.Utilities.Entities
{
    public class TimeTickerEntity : TimeTickerEntity<TimeTickerEntity>
    { }

    public class TimeTickerEntity<TTicker> : BaseTickerEntity, IChangeSource where TTicker : TimeTickerEntity<TTicker>
    {
        [JsonInclude]
        public virtual TickerStatus Status { get; internal set; }
        [JsonInclude]
        public virtual string LockHolder { get; internal set; }
        public virtual byte[] Request { get; set; }
        public virtual DateTime? ExecutionTime { get; set; }
        [JsonInclude]
        public virtual DateTime? LockedAt { get; internal set; }
        [JsonInclude]
        public virtual DateTime? ExecutedAt { get; internal set; }
        [JsonInclude]
        public virtual string ExceptionMessage { get; internal set; }
        [JsonInclude]
        public virtual string SkippedReason { get; internal set; }
        [JsonInclude]
        public virtual long ElapsedTime { get; internal set; }
        public virtual int Retries { get; set; }
        [JsonInclude]
        public virtual int RetryCount { get; internal set; }
        public virtual int[] RetryIntervals { get; set; }
        [JsonInclude]
        public virtual Guid? ParentId { get; internal set; }
        [JsonIgnore]
        public virtual TTicker Parent { get; internal set; }
        public virtual ICollection<TTicker> Children { get; set; } = new List<TTicker>();
        public virtual RunCondition? RunCondition { get; set; }

        IEnumerable<OpenTickerChange> IChangeSource.ToChanges(OpenTickerChangeAction action) => ToChanges(action, ParentId);

        private IEnumerable<OpenTickerChange> ToChanges(OpenTickerChangeAction action, Guid? parentId)
        {
            var ended = ExecutedAt != null;
            yield return new OpenTickerChange
            {
                Subject = OpenTickerChangeSubject.TimeTicker,
                Action = action,
                Id = Id,
                ParentId = parentId,
                RunCondition = parentId is null ? null : RunCondition,
                Function = Function,
                Description = Description,
                Status = Status,
                ExecutionTime = ExecutionTime,
                ExecutedAt = ExecutedAt,
                ElapsedTime = ended ? ElapsedTime : null,
                RetryCount = RetryCount,
                Retries = Retries,
                ExceptionDetails = ExceptionMessage ?? SkippedReason
            };

            if (action != OpenTickerChangeAction.Added || Children is null)
                yield break;

            foreach (var child in Children)
            foreach (var change in child.ToChanges(action, Id))
                yield return change;
        }
    }
}