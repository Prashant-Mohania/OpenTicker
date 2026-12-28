using System;
using System.Threading;
using System.Threading.Tasks;
using OpenTicker.Utilities.Interfaces;

namespace OpenTicker.Utilities.Temps;

/// <summary>
/// No-operation implementation of IOpenTickerHostScheduler.
/// Used when background services are disabled (queue-only mode).
/// </summary>
internal class NoOpOpenTickerHostScheduler : IOpenTickerHostScheduler
{
    public bool IsRunning => false;

    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public void RestartIfNeeded(DateTime? dateTime)
    {
        // No-op: scheduler not running
    }

    public void Restart()
    {
        // No-op: scheduler not running
    }
}
