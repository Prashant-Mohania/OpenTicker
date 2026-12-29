namespace OpenTicker.Utilities.Interfaces
{
    /// <summary>What an <see cref="IOpenTickerChangeListener"/> is told about.</summary>
    public enum OpenTickerChange
    {
        /// <summary>A time ticker was added, updated, removed, or its run moved on.</summary>
        TimeTickers,

        /// <summary>A cron ticker was added, updated or removed, or one of its runs moved on.</summary>
        CronTickers
    }

    /// <summary>
    /// Told when tickers change on this server, so a dashboard can refresh without polling. Register one or more as singletons:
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
