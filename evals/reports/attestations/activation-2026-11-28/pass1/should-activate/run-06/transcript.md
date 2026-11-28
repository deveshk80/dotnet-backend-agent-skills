# Transcript — session 6828380c-710b-4dac-8cba-a2432dff3522

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-25T19:00:31.953Z
- Updated: 2026-11-25T19:00:36.351Z
- Model requests: gpt-6-luna ×2

## Turn 0 — user

How do I use a scoped DbContext inside a hosted service?

## Turn 0 — assistant

`AddHostedService<T>()` registers the hosted service as a singleton, while `DbContext` is scoped. Don’t inject the context directly into the hosted service. Inject `IServiceScopeFactory` and create a scope for each unit of work:

```csharp
public sealed class CleanupWorker(IServiceScopeFactory scopeFactory)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            await CleanupAsync(db, stoppingToken);

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }

    private static async Task CleanupAsync(
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        // Use the context for this iteration.
        await db.SaveChangesAsync(cancellationToken);
    }
}
```

Register the context normally:

```csharp
services.AddDbContext<AppDbContext>(options => /* configure options */);
services.AddHostedService<CleanupWorker>();
```

The scope owns the context and disposes it when the iteration ends. Don’t keep the scope or `DbContext` for the worker’s whole lifetime, and don’t use one context concurrently across parallel work—create a separate scope per independent operation.
