using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTicker.Utilities;
using OpenTicker.Utilities.Enums;

namespace OpenTicker.BackgroundServices;

internal class OpenTickerStartupValidator : IHostedService
{
    private readonly TickerExecutionContext _executionContext;
    private readonly OpenTickerInitializerHostedService _initializer;
    private readonly ILogger<OpenTickerStartupValidator> _logger;

    public OpenTickerStartupValidator(
        TickerExecutionContext executionContext,
        OpenTickerInitializerHostedService initializer,
        ILogger<OpenTickerStartupValidator> logger)
    {
        _executionContext = executionContext;
        _initializer = initializer;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (!_initializer.InitializationRequested)
        {
            const string message = "OpenTicker — UseOpenTicker() was not called. Call app.UseOpenTicker() before app.Run() to initialize the scheduler.";
            _logger.LogWarning(message);
            _executionContext.NotifyCoreAction?.Invoke(message, CoreNotifyActionType.NotifyHostExceptionMessage);
        }
        else if (TickerFunctionProvider.TickerFunctions.Count == 0)
        {
            const string message = "OpenTicker — No ticker functions registered. Ensure you have methods decorated with [TickerFunction].";
            _logger.LogWarning(message);
            _executionContext.NotifyCoreAction?.Invoke(message, CoreNotifyActionType.NotifyHostExceptionMessage);
        }

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
