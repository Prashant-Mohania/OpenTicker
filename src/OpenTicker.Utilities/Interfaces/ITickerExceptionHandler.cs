using System;
using System.Threading.Tasks;
using OpenTicker.Utilities.Enums;

namespace OpenTicker.Utilities.Interfaces
{
    public interface ITickerExceptionHandler
    {
        public Task HandleExceptionAsync(Exception exception, Guid tickerId, TickerType tickerType);
        public Task HandleCanceledExceptionAsync(Exception exception, Guid tickerId, TickerType tickerType);
    }
}
