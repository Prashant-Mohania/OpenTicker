# Several servers

You can run your app on several servers that share one database. Each job is locked by the server that picks it up, so only that server runs it.

- **Use the same storage everywhere.** In-memory storage isn't shared.
- **Give every server its own name.** The default is the machine's name. If two copies of the app run on one machine, set the name yourself:

  ```csharp
  options.ConfigureScheduler(scheduler => scheduler.NodeIdentifier = "worker-1");
  ```

- **Set the [time zone](./scheduling#time-zones)** if the servers' own zones could differ.

## Limits are for each server

`MaxConcurrency`, a job's `maxConcurrency` and `SkipIfAlreadyRunning()` count only what's running on the same server. With three servers, a job with `maxConcurrency: 1` can run three times at once.

Stopping a job works only on the server that's running it.

## When a server stops

With Entity Framework Core, a server that crashed releases the jobs it was holding when it starts again **with the same name**. Containers often get a new name each time, so for those either set `NodeIdentifier` to something fixed or add Redis.

With [Redis](./storage#redis), every server reports that it's alive once a minute, and the others release the jobs of one that has gone quiet. This works next to a database too. Change the interval with `NodeHeartbeatInterval`:

```csharp
options.AddStackExchangeRedis(redis =>
{
    redis.Configuration = "localhost:6379";
    redis.NodeHeartbeatInterval = TimeSpan.FromSeconds(30);
});
```

A job that was cut off can run again from the start, so write jobs that are safe to repeat.
