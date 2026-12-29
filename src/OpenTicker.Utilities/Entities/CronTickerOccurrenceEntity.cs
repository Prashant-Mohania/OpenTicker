using System;
using System.Collections.Generic;
using OpenTicker.Utilities.Enums;
using OpenTicker.Utilities.Interfaces;

namespace OpenTicker.Utilities.Entities
{
    public class CronTickerOccurrenceEntity<TCronTicker> : IChangeSource where TCronTicker : CronTickerEntity
    {
        public virtual Guid Id { get; set; }
        public virtual TickerStatus Status { get; set; }
        public virtual string LockHolder { get; set; }
        public virtual DateTime ExecutionTime { get; set; }
        public virtual Guid CronTickerId { get; set; }
        public virtual DateTime? LockedAt { get; set; }
        public virtual DateTime? ExecutedAt { get; set; }
        public virtual TCronTicker CronTicker { get; set; }
        public virtual string ExceptionMessage { get; set; }
        public virtual string SkippedReason { get; set; }
        public virtual long ElapsedTime { get; set; }
        public virtual int RetryCount { get; set; }
        public virtual DateTime CreatedAt { get; set; }
        public virtual DateTime UpdatedAt { get; set; }

        IEnumerable<OpenTickerChange> IChangeSource.ToChanges(OpenTickerChangeAction action)
        {
            yield return new OpenTickerChange
            {
                Subject = OpenTickerChangeSubject.CronTickerOccurrence,
                Action = action,
                Id = Id,
                ParentId = CronTickerId,
                Function = CronTicker?.Function,
                Description = CronTicker?.Description,
                Status = Status,
                ExecutionTime = ExecutionTime,
                ExecutedAt = ExecutedAt,
                ElapsedTime = ExecutedAt != null ? ElapsedTime : null,
                RetryCount = RetryCount,
                Retries = CronTicker?.Retries,
                ExceptionDetails = ExceptionMessage ?? SkippedReason
            };
        }
    }
}
