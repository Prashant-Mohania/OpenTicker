using System.Threading;
using System.Threading.Tasks;
using OpenTicker.Utilities.Models;

namespace OpenTicker.Utilities.Interfaces
{
    public interface IOpenTickerDispatcher
    {
        /// <summary>
        /// Indicates whether the dispatcher is functional (background services enabled).
        /// When false, DispatchAsync will be a no-op.
        /// </summary>
        bool IsEnabled { get; }
        
        Task DispatchAsync(InternalFunctionContext[] contexts, CancellationToken cancellationToken = default);
    }
}

