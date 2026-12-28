using System.Threading;
using System.Threading.Tasks;
using OpenTicker.Utilities.Models;

namespace OpenTicker.Utilities.Interfaces
{
    public interface ITickerExecutionTaskHandler
    {
        Task ExecuteTaskAsync(InternalFunctionContext context, bool isDue, CancellationToken cancellationToken = default);
    }
}

