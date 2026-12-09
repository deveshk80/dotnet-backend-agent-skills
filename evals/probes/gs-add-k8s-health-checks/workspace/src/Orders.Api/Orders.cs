using System.Collections.Concurrent;

namespace Orders.Api;

public sealed record Order(Guid Id, string CustomerId, decimal Total);

public interface IOrderDatabase
{
    Task<Order?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task AddAsync(Order order, CancellationToken cancellationToken);

    /// <summary>Runs <c>SELECT 1</c>. Throws if the database can't be reached.</summary>
    Task PingAsync(CancellationToken cancellationToken);
}

public sealed class InMemoryOrderDatabase : IOrderDatabase
{
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();

    public Task<Order?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_orders.TryGetValue(id, out var order) ? order : null);

    public Task AddAsync(Order order, CancellationToken cancellationToken)
    {
        _orders[order.Id] = order;
        return Task.CompletedTask;
    }

    public Task PingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
