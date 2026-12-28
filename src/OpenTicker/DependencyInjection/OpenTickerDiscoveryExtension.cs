using System.Reflection;
using OpenTicker.Utilities;
using OpenTicker.Utilities.Entities;

namespace OpenTicker.DependencyInjection;

public static class OpenTickerDiscoveryExtension
{
    private const string GeneratedClassSuffix = "OpenTickerInstanceFactoryExtensions";
    
    /// <summary>
    /// Loads the assemblies to initialize the source generated code.
    /// </summary>
    public static TickerOptionsBuilder<TTimeTicker, TCronTicker> AddOpenTickerDiscovery<TTimeTicker, TCronTicker>(
        this TickerOptionsBuilder<TTimeTicker, TCronTicker> tickerConfiguration, 
        Assembly[] assemblies)
        where TTimeTicker : TimeTickerEntity<TTimeTicker>, new()
        where TCronTicker : CronTickerEntity, new()
    {
        var assembliesToLoad = assemblies ?? [];

        foreach (var assembly in assembliesToLoad)
        {
            if(!string.IsNullOrEmpty(assembly.FullName))
                Assembly.Load(assembly.FullName);
        }
        
        return tickerConfiguration;
    }
}