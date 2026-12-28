using System;
using System.Threading;
using System.Threading.Tasks;

namespace OpenTicker.Utilities.Interfaces
{
    public interface IOpenTickerHostScheduler
    {
        public bool IsRunning { get; }
        Task StartAsync(CancellationToken cancellationToken = default);
        Task StopAsync(CancellationToken cancellationToken = default);
        void RestartIfNeeded(DateTime? dateTime);
        void Restart();
    }
}
