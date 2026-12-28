namespace OpenTicker.Utilities.Enums
{
    public enum OpenTickerStartMode
    {
        /// <summary>
        /// Start job processing immediately when UseOpenTicker is called.
        /// Background services are registered and start automatically.
        /// </summary>
        Immediate,
        
        /// <summary>
        /// Background services are registered but skip the first run.
        /// Job processing needs to be started manually via IOpenTickerHostScheduler.
        /// </summary>
        Manual
    }
}