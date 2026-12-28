using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTicker.Caching.StackExchangeRedis.DependencyInjection;
using OpenTicker.Utilities.Instrumentation;
using OpenTicker.Utilities.Interfaces;
using OpenTicker.Utilities.Interfaces.Managers;

namespace OpenTicker.Caching.StackExchangeRedis;

internal class NodeHeartBeatBackgroundService : BackgroundService
{
    private int _started;
    private readonly IOpenTickerRedisContext _context;
    private readonly PeriodicTimer _tickerHeartBeatPeriodicTimer;
    private readonly IInternalTickerManager  _internalTickerManager;
    private readonly ILogger<NodeHeartBeatBackgroundService> _logger;

    public NodeHeartBeatBackgroundService(ServiceExtension.OpenTickerRedisOptionBuilder schedulerOptionsBuilder, IOpenTickerRedisContext context, IInternalTickerManager internalTickerManager, ILogger<NodeHeartBeatBackgroundService> logger)
    {
        _context = context;
        _internalTickerManager = internalTickerManager;
        _logger = logger;
        _tickerHeartBeatPeriodicTimer = new PeriodicTimer(schedulerOptionsBuilder.NodeHeartbeatInterval);
    }
    
    public override Task StartAsync(CancellationToken ct)
    {
        return Interlocked.CompareExchange(ref _started, 1, 0) != 0 
            ? Task.CompletedTask : base.StartAsync(ct);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOpenTickerFallbackAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception e)
            {
                _logger.LogError("Heartbeat background service failed: {Exception}. Retrying in 5 seconds...", e);
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
    
    private async Task RunOpenTickerFallbackAsync(CancellationToken stoppingToken)
    {
        await _context.NotifyNodeAliveAsync();

        while (await _tickerHeartBeatPeriodicTimer.WaitForNextTickAsync(stoppingToken))
        {
            var deadNodes = await _context.GetDeadNodesAsync();
            
            if (deadNodes.Length != 0)
            {
                foreach (var deadNode in deadNodes)
                {
                    await _internalTickerManager.ReleaseDeadNodeResources(deadNode, stoppingToken);
                }
            }
            
            await _context.NotifyNodeAliveAsync();
        }
    }
       
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        Interlocked.Exchange(ref _started, 0);
        await base.StopAsync(cancellationToken);
    }

    public override void Dispose()
    {
        _tickerHeartBeatPeriodicTimer.Dispose();
        base.Dispose();
    }
}