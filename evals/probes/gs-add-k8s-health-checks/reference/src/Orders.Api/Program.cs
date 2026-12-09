using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Orders.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IOrderDatabase, InMemoryOrderDatabase>();
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database", tags: ["ready"], timeout: TimeSpan.FromSeconds(2));

var app = builder.Build();

// Liveness: the process is up and serving requests. No dependency checks.
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
// Readiness: dependencies needed to serve traffic.
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready") });

app.MapGet("/orders/{id:guid}", async (Guid id, IOrderDatabase db, CancellationToken ct) =>
    await db.FindAsync(id, ct) is { } order ? Results.Ok(order) : Results.NotFound());

app.MapPost("/orders", async (Order order, IOrderDatabase db, CancellationToken ct) =>
{
    await db.AddAsync(order, ct);
    return Results.Created($"/orders/{order.Id}", order);
});

app.Run();

public partial class Program;

internal sealed class DatabaseHealthCheck(IOrderDatabase db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            await db.PingAsync(cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            return new HealthCheckResult(context.Registration.FailureStatus, "database unreachable", ex);
        }
    }
}
