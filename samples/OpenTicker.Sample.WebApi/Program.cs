using Microsoft.EntityFrameworkCore;
using OpenTicker.Dashboard.DependencyInjection;
using OpenTicker.DependencyInjection;
using OpenTicker.EntityFrameworkCore.DbContextFactory;
using OpenTicker.EntityFrameworkCore.DependencyInjection;
using OpenTicker.Utilities.Base;
using OpenTicker.Utilities.Entities;
using OpenTicker.Utilities.Interfaces.Managers;

var builder = WebApplication.CreateBuilder(args);

// OpenTicker setup with SQLite operational store (file-based)
builder.Services.AddOpenTicker(options =>
{
    options.AddOperationalStore(efOptions =>
    {
        efOptions.UseOpenTickerDbContext<OpenTickerDbContext>(dbOptions =>
        {
            dbOptions.UseSqlite(
                "Data Source=openticker-webapi.db",
                b => b.MigrationsAssembly("OpenTicker.Sample.WebApi"));
        });
    });
    options.AddDashboard();
});

var app = builder.Build();

// Ensure OpenTicker operational store schema is applied
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OpenTickerDbContext>();
    db.Database.Migrate();
}

// Activate OpenTicker job processor (mirrors docs' minimal setup)
app.UseOpenTicker();

// Minimal endpoint to schedule the sample job
app.MapPost("/schedule-sample", async (ITimeTickerManager<TimeTickerEntity> manager) =>
{
    var result = await manager.AddAsync(new TimeTickerEntity
    {
        Function = "WebApiSample_HelloWorld",
        ExecutionTime = DateTime.UtcNow.AddSeconds(5)
    });

    return Results.Ok(new { result.Result.Id, ScheduledFor = result.Result.ExecutionTime });
});

app.Run();

// Simple sample job
public class SampleJobs
{
    [TickerFunction("WebApiSample_HelloWorld")]
    public Task HelloWorldAsync(TickerFunctionContext context, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[WebApi] Hello from OpenTicker! Id={context.Id}, ScheduledFor={context.ScheduledFor:O}");
        return Task.CompletedTask;
    }
}
