# Transcript — session 0779bb4a-2e3e-489b-9e19-90e9c468db39

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-27T19:05:53.212Z
- Updated: 2026-11-27T19:05:56.053Z
- Model requests: gpt-6-luna ×2

## Turn 0 — user

How do I use a scoped DbContext inside a hosted service?

## Turn 0 — assistant

A hosted service is a **singleton**, while `DbContext` is **scoped**. Don’t inject the context directly into the hosted service. Inject `IServiceScopeFactory` and create a scope for each unit of work:

```csharp
public sealed class Worker(IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Do one unit of work. Pass the token to EF Core operations.
            var items = await db.Items
                .Where(x => !x.Processed)
                .ToListAsync(stoppingToken);

            // Process and save items here.
            // await db.SaveChangesAsync(stoppingToken);

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
```

Register both as usual:

```csharp
services.AddDbContext<AppDbContext>(options => /* configure options */);
services.AddHostedService<Worker>();
```

The scope is disposed at the end of each iteration, so the context is disposed too. Don’t share one `DbContext` across iterations or use it for concurrent operations.
