using System;
using OpenTicker.Utilities.Interfaces;

namespace OpenTicker
{
    internal class TickerSystemClock : ITickerClock
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
