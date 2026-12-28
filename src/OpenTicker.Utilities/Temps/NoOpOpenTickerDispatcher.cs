using System.Threading;
using System.Threading.Tasks;
using OpenTicker.Utilities.Interfaces;
using OpenTicker.Utilities.Models;

namespace OpenTicker.Utilities.Temps;

/// <summary>
/// No-operation implementation of IOpenTickerDispatcher.
/// Used when background services are disabled (queue-only mode).
/// </summary>
internal class NoOpOpenTickerDispatcher : IOpenTickerDispatcher
{
    public bool IsEnabled => false;
    
    public Task DispatchAsync(InternalFunctionContext[] contexts, CancellationToken cancellationToken = default)
    {
        // No-op: dispatcher not available in queue-only mode
        return Task.CompletedTask;
    }

    public Task DispatchAsync(InternalFunctionContext context, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
