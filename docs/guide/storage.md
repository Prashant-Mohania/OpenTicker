# Storage

Choose one. With none, jobs are kept in memory and lost when the app stops, which suits tests and trying things out.

## Entity Framework Core

This example uses SQLite. PostgreSQL, SQL Server and MySQL work the same way with their own EF Core provider.

```bash
dotnet add package OpenTicker.EntityFrameworkCore --prerelease
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version "10.0.*"
dotnet add package Microsoft.EntityFrameworkCore.Design --version "10.0.*"
```

On .NET 8 or 9, use `8.0.*` or `9.0.*` for the last two.

```csharp
using Microsoft.EntityFrameworkCore;
using OpenTicker.DependencyInjection;
using OpenTicker.EntityFrameworkCore.DbContextFactory;
using OpenTicker.EntityFrameworkCore.DependencyInjection;

builder.Services.AddOpenTicker(options =>
    options.AddOperationalStore(ef => ef.UseOpenTickerDbContext<OpenTickerDbContext>(db =>
        db.UseSqlite("Data Source=openticker.db",
            sqlite => sqlite.MigrationsAssembly(typeof(Program).Assembly.GetName().Name)))));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<OpenTickerDbContext>().Database.MigrateAsync();
}

app.UseOpenTicker();
```

Create the tables before `UseOpenTicker()`, as above.

### Create the migration

`dotnet ef` can't find `OpenTickerDbContext` by itself, so add this class to your app:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using OpenTicker.EntityFrameworkCore.DbContextFactory;

public class OpenTickerDbContextFactory : IDesignTimeDbContextFactory<OpenTickerDbContext>
{
    public OpenTickerDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<OpenTickerDbContext>()
            .UseSqlite("Data Source=openticker.db",
                sqlite => sqlite.MigrationsAssembly(typeof(Program).Assembly.GetName().Name))
            .Options;

        return new OpenTickerDbContext(options);
    }
}
```

Then create the migration, and add another with a new name whenever you upgrade OpenTicker:

```bash
dotnet tool install --global dotnet-ef   # if you don't have it
dotnet ef migrations add InitialOpenTicker --context OpenTickerDbContext --output-dir Migrations/OpenTicker
```

Don't use `EnsureCreated()`. A database made that way never gets the columns that a later version adds.

On databases that have schemas, the tables go in the `ticker` schema.

### Use your own DbContext

To keep the tables in the same context as the rest of your app, register the context first and point OpenTicker to it. Your next migration then includes OpenTicker's tables.

```csharp
using OpenTicker.EntityFrameworkCore.Customizer;

builder.Services.AddDbContext<AppDbContext>(db => db.UseSqlite("Data Source=app.db"));

builder.Services.AddOpenTicker(options =>
    options.AddOperationalStore(ef =>
        ef.UseApplicationDbContext<AppDbContext>(ConfigurationType.UseModelCustomizer)));
```

## MongoDB

```bash
dotnet add package OpenTicker.MongoDB --prerelease
```

```csharp
using OpenTicker.MongoDB.DependencyInjection;

builder.Services.AddOpenTicker(options =>
    options.AddOperationalStore(mongo => mongo.UseOpenTickerMongoClient(
        connectionString: "mongodb://localhost:27017",
        databaseName: "openticker")));
```

If your app already registers an `IMongoClient`, call `UseExistingMongoClient("openticker")` instead. OpenTicker creates its indexes at startup and doesn't need a replica set. Its collections start with `ticker_`, which `SetCollectionPrefix` changes.

## Redis

```bash
dotnet add package OpenTicker.Caching.StackExchangeRedis --prerelease
```

```csharp
using OpenTicker.Caching.StackExchangeRedis.DependencyInjection;

builder.Services.AddOpenTicker(options =>
    options.AddStackExchangeRedis(redis => redis.Configuration = "localhost:6379"));
```

Redis can lose data when it restarts, depending on how it's set up, so turn on persistence if your jobs matter.

You can also add Redis next to Entity Framework Core or MongoDB. Jobs then stay in that database, and Redis is used to [find servers that have stopped](./several-servers).
