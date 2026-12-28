using System.Text.Json;
using OpenTicker.Caching.StackExchangeRedis;
using OpenTicker.Utilities.Entities;
using OpenTicker.Utilities.Enums;
using OpenTicker.Utilities.Interfaces;

namespace OpenTicker.Tests;

public sealed class TrimSafeSerializationTests
{
    [Fact]
    public void UpdateNodeHeartBeatAsync_AcceptsJsonElement()
    {
        var method = typeof(IOpenTickerNotificationHubSender).GetMethod("UpdateNodeHeartBeatAsync");

        Assert.NotNull(method);

        var parameters = method!.GetParameters();
        Assert.Single(parameters);
        Assert.Equal(typeof(JsonElement), parameters[0].ParameterType);
    }

    [Fact]
    public void UpdateHostStatus_AcceptsBool()
    {
        var method = typeof(IOpenTickerNotificationHubSender).GetMethod("UpdateHostStatus");

        Assert.NotNull(method);

        var parameters = method!.GetParameters();
        Assert.Single(parameters);
        Assert.Equal(typeof(bool), parameters[0].ParameterType);
    }

    [Fact]
    public void RedisContext_HasTypeInfo_For_ICollectionTimeTickerEntity()
    {
        var typeInfo = RedisContextJsonSerializerContext.Default.Options.GetTypeInfo(typeof(ICollection<TimeTickerEntity>));
        Assert.NotNull(typeInfo);
    }

    [Fact]
    public void TimeTickerEntity_WithChildren_RoundTripsViaRedisContext()
    {
        // Verifies that a TimeTickerEntity with a populated Children collection survives a full
        // serialize→deserialize round-trip using the RedisContextJsonSerializerContext.
        var parent = new TimeTickerEntity { Id = Guid.NewGuid() };
        var child = new TimeTickerEntity { Id = Guid.NewGuid() };
        parent.Children = new List<TimeTickerEntity> { child };

        var json = JsonSerializer.Serialize(parent, RedisContextJsonSerializerContext.Default.TimeTickerEntity);
        var deserialized = JsonSerializer.Deserialize(json, RedisContextJsonSerializerContext.Default.TimeTickerEntity);

        Assert.NotNull(deserialized);
        Assert.Single(deserialized.Children);
        Assert.Equal(child.Id, deserialized.Children.First().Id);
    }
}
