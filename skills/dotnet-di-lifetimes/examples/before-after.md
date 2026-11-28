# Before and after

The **before** snippets are defective and are not compiled. The **after**
patterns are compiled in `Program.cs` on .NET SDK 10.0.404.

## 1. Captive dependency in a cache

### Before

```csharp
services.AddScoped<UnitOfWork>();
services.AddSingleton<ReportCache>();

public sealed class ReportCache(UnitOfWork unitOfWork)
{
    private OrderSummary? _cached;

    public OrderSummary GetSummary() =>
        _cached ??= new OrderSummary(
            unitOfWork.Orders.Count,
            unitOfWork.Orders.Sum(order => order.Amount));
}
```

Why it is wrong: the singleton captures one scoped unit of work for the process.
Scope validation throws at startup; without validation the unit is never
released and the cached summary can go stale.

### After

```csharp
services.AddScoped<UnitOfWork>();
services.AddScoped<ReportCache>(); // lifetime matches the unit of work
```

If the cache must stay process-wide, keep it singleton but resolve scoped data
inside a created scope:

```csharp
public sealed class ReportCacheRefresher(IServiceScopeFactory scopeFactory)
{
    public async Task<OrderSummary> RefreshAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var cache = scope.ServiceProvider.GetRequiredService<ReportCache>();
        return cache.GetSummary();
    }
}
```

Trade-off: a scoped cache has a lower hit rate; a singleton refresher adds a
scope per refresh. Choose based on whether the data is per-request or
process-wide, and say which you chose.

## 2. Hosted service capturing a scoped store

### Before

```csharp
services.AddScoped<IOutboxStore, InMemoryOutboxStore>();
services.AddHostedService<OutboxWorker>();

public sealed class OutboxWorker(IOutboxStore store) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            foreach (var order in store.GetPending())
            {
                store.MarkProcessed(order.Id);
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
```

Why it is wrong: `AddHostedService` registers a singleton. The scoped store is
created once and held for the process; a `DbContext` in that position is also
shared across iterations and cannot be used concurrently.

### After

```csharp
public sealed class OutboxWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var store = scope.ServiceProvider.GetRequiredService<IOutboxStore>();

            foreach (var order in store.GetPending())
            {
                store.MarkProcessed(order.Id);
                logger.LogInformation("Processed {OrderId}", order.Id);
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
```

## 3. Disposal ownership

### Before

```csharp
public sealed class ReportJob
{
    public void Run()
    {
        var connection = new Connection(); // never disposed
        connection.Open();
    }
}
```

### After

```csharp
public sealed class ReportJob(ConnectionFactory factory)
{
    public void Run()
    {
        using var connection = factory.Create();
        connection.Open();
    }
}
```

The factory may be a singleton; the object it creates is caller-owned. If the
object implements `IAsyncDisposable`, use `await using`.

## 4. Wrong “fix” to avoid

```csharp
// Do not do this.
builder.Services.Configure<ServiceProviderOptions>(options =>
    options.ValidateScopes = false);
```

This hides startup failures while the captive dependency, stale state or leak
remains. Fix ownership, then keep validation enabled.
