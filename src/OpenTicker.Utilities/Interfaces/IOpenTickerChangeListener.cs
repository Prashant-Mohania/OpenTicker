using System;
using OpenTicker.Utilities.Enums;

namespace OpenTicker.Utilities.Interfaces
{
    /// <summary>What an <see cref="OpenTickerChange"/> is about.</summary>
    public enum OpenTickerChangeSubject
    {
        /// <summary>A job that runs once.</summary>
        TimeTicker,

        /// <summary>A recurring schedule.</summary>
        CronTicker,

        /// <summary>One run of a recurring schedule.</summary>
        CronTickerOccurrence
    }

    /// <summary>What happened to it.</summary>
    public enum OpenTickerChangeAction
    {
        Added,

        /// <summary>It was edited, or its run was queued, started, retried or ended.</summary>
        Updated,

        /// <summary>It was deleted. Only <see cref="OpenTickerChange.Id"/> is known.</summary>
        Removed
    }

    /// <summary>
    /// One change to a ticker, with enough to show it without reading the database. Job arguments aren't included.
    /// A value is null when it doesn't apply or OpenTicker doesn't know it at that moment.
    /// </summary>
    public sealed class OpenTickerChange
    {
        public OpenTickerChangeSubject Subject { get; init; }
        public OpenTickerChangeAction Action { get; init; }
        public Guid Id { get; init; }

        /// <summary>The cron ticker of an occurrence, or the previous step of a chained time ticker.</summary>
        public Guid? ParentId { get; init; }

        /// <summary>How the previous step has to end for this step of a chain to run. Null while the step runs.</summary>
        public RunCondition? RunCondition { get; init; }

        public string Function { get; init; }
        public string Description { get; init; }

        /// <summary>Null for cron tickers, which have no status of their own.</summary>
        public TickerStatus? Status { get; init; }

        /// <summary>When the run is or was due, in UTC.</summary>
        public DateTime? ExecutionTime { get; init; }

        /// <summary>When the run ended, in UTC.</summary>
        public DateTime? ExecutedAt { get; init; }

        /// <summary>How long the run took, in milliseconds, once it has ended.</summary>
        public long? ElapsedTime { get; init; }

        public int? RetryCount { get; init; }
        public int? Retries { get; init; }

        /// <summary>The error, or why the run was skipped, in the form OpenTicker stores it.</summary>
        public string ExceptionDetails { get; init; }

        /// <summary>The schedule of a cron ticker.</summary>
        public string Expression { get; init; }

        /// <summary>Whether a cron ticker is switched on.</summary>
        public bool? IsEnabled { get; init; }
    }

    /// <summary>
    /// Told when tickers change on this server, so a dashboard can stay current without polling. Register one or more as singletons:
    /// <c>services.AddSingleton&lt;IOpenTickerChangeListener, MyListener&gt;()</c>.
    /// Changes made on other servers, or straight in the database, aren't reported.
    /// </summary>
    public interface IOpenTickerChangeListener
    {
        /// <summary>
        /// Called after the change is stored, on the thread that made it. Return at once and do the work elsewhere:
        /// a slow listener delays jobs. Exceptions are logged and otherwise ignored.
        /// </summary>
        void OnChanged(OpenTickerChange change);
    }
}
