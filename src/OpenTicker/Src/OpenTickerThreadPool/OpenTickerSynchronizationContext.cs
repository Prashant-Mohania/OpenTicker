using System.Threading;

namespace OpenTicker.OpenTickerThreadPool;

/// <summary>
/// Custom SynchronizationContext that keeps async continuations on OpenTicker worker threads.
/// Ensures true concurrency control by preventing execution from switching to ThreadPool.
/// Uses flexible thread assignment for optimal performance and load balancing.
/// </summary>
internal sealed class OpenTickerSynchronizationContext : SynchronizationContext
{
    private readonly OpenTickerTaskScheduler _scheduler;

    public OpenTickerSynchronizationContext(OpenTickerTaskScheduler scheduler)
    {
        _scheduler = scheduler;
    }

    /// <summary>
    /// Posts async continuations to OpenTicker workers with circular dependency protection.
    /// Uses direct execution if called from within a OpenTicker worker to prevent deadlocks.
    /// </summary>
    public override void Post(SendOrPostCallback d, object state)
    {
        // Check if we're already on a OpenTicker worker thread using ThreadStatic flag
        if (OpenTickerTaskScheduler.IsOpenTickerWorkerThread)
        {
            // We're on a OpenTicker worker - execute directly to avoid circular queueing
            try 
            { 
                d(state); 
            } 
            catch 
            { 
                /* swallow continuation exceptions */ 
            }
        }
        else
        {
            // We're not on a OpenTicker worker - safe to queue the continuation
            _scheduler.PostContinuation(d, state);
        }
    }

    /// <summary>
    /// Sends synchronous operations (not typically used in async scenarios).
    /// </summary>
    public override void Send(SendOrPostCallback d, object state)
    {
        // For synchronous operations, execute directly
        d(state);
    }
}