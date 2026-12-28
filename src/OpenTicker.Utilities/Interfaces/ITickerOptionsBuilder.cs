using System;

namespace OpenTicker.Utilities.Interfaces;

internal interface ITickerOptionsBuilder
{
    internal TimeSpan TimeOutChecker { get; }
}