using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Orders.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IOrderDatabase, InMemoryOrderDatabase>();
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database", tags: ["ready"]);

var app = builder.Build();

app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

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
