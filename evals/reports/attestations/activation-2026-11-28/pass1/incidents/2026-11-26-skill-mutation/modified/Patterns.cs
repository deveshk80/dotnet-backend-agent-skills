using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DotnetDiLifetimes.Examples;

public sealed record OrderSnapshot(Guid Id, decimal Amount);

public sealed record OrderSummary(int OrderCount, decimal TotalAmount);

public sealed class UnitOfWork : IAsyncDisposable
{
    public IReadOnlyList<OrderSnapshot> Orders { get; } =
    [
        new(Guid.Parse("11111111-1111-1111-1111-111111111111"), 120.50m),
        new(Guid.Parse("22222222-2222-2222-2222-222222222222"), 80.00m),
        new(Guid.Parse("33333333-3333-3333-3333-333333333333"), 45.25m),
    ];

    public bool Disposed { get; private set; }

    public ValueTask DisposeAsync()
    {
        Disposed = true;
        return ValueTask.CompletedTask;
    }
}

/// <summary>Scoped: one cache per unit of work.</summary>
public sealed class ReportCache(UnitOfWork unitOfWork)
{
    private OrderSummary? _cached;

    public OrderSummary GetSummary() =>
        _cached ??= new OrderSummary(
            unitOfWork.Orders.Count,
            unitOfWork.Orders.Sum(order => order.Amount));
}

public sealed class SingletonCapturingScopedService(UnitOfWork unitOfWork)
{
    public UnitOfWork UnitOfWork { get; } = unitOfWork;
}

/// <summary>
/// Singleton that needs scoped data. It creates a scope per refresh and disposes
/// it, instead of capturing <see cref="UnitOfWork"/>.
/// </summary>
public sealed class ReportCacheRefresher(IServiceScopeFactory scopeFactory)
{
    public async Task<OrderSummary> RefreshAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var cache = scope.ServiceProvider.GetRequiredService<ReportCache>();
        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();
        return cache.GetSummary();
    }
}

public sealed class ConnectionFactory
{
    public Connection Create() => new();
}

public sealed class Connection : IDisposable
{
    public bool Disposed { get; private set; }

    public void Dispose() => Disposed = true;
}

public interface IOutboxStore
{
    IReadOnlyList<OrderSnapshot> GetPending();

    void MarkProcessed(Guid id);
}

public sealed class InMemoryOutboxStore : IOutboxStore
{
    private readonly List<OrderSnapshot> _orders =
    [
        new(Guid.Parse("33333333-3333-3333-3333-333333333333"), 45.25m),
    ];

    public IReadOnlyList<OrderSnapshot> GetPending() => _orders.ToArray();

    public void MarkProcessed(Guid id) => _orders.RemoveAll(order => order.Id == id);
}

/// <summary>
/// Hosted services are singletons. This worker injects the scope factory and
/// resolves the scoped store inside each unit of work.
/// </summary>
public sealed class OutboxWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxWorker> logger) : BackgroundService
{
    public async Task<int> RunOnceAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<IOutboxStore>();

        var pending = store.GetPending();
        foreach (var order in pending)
        {
            store.MarkProcessed(order.Id);
            logger.LogInformation("Processed synthetic order {OrderId}", order.Id);
        }

        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();
        return pending.Count;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await RunOnceAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
