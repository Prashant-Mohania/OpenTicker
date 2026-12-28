using System;
using System.Threading;
using System.Threading.Tasks;
using OpenTicker.Utilities.Enums;

namespace OpenTicker.Utilities.Interfaces
{
    /// <summary>
    /// Abstraction for the internal OpenTicker task scheduler.
    /// </summary>
    public interface IOpenTickerTaskScheduler
    {
        ValueTask QueueAsync(
            Func<CancellationToken, Task> work,
            TickerTaskPriority priority,
            CancellationToken cancellationToken = default);

        void Freeze();

        void Resume();

        bool IsFrozen { get; }

        int ActiveWorkers { get; }

        int TotalQueuedTasks { get; }

        bool IsDisposed { get; }

        string GetDiagnostics();

        Task<bool> WaitForRunningTasksAsync(TimeSpan? timeout = null);
    }
}

