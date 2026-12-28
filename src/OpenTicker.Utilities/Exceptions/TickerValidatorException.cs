using System;

namespace OpenTicker.Utilities.Exceptions
{
    public class TickerValidatorException : Exception
    {
        public TickerValidatorException(string message) : base(message)
        {
        }
    }
}
