using System;

namespace OpenTicker.Utilities.Interfaces
{
    public interface ITickerClock
    {
        DateTime UtcNow { get; }
    }
}
