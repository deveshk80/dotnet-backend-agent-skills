using System.Collections.Concurrent;

namespace Shop.Api;

public enum OrderStatus { Pending, Shipped, Cancelled }

public sealed record OrderLine(string Sku, int Quantity, decimal UnitPrice);

public sealed record Order(int Id, string CustomerId, OrderStatus Status, IReadOnlyList<OrderLine> Lines, string ShippingAddress);

public sealed class OrderStore
{
    private readonly ConcurrentDictionary<int, Order> _orders = new();

    public OrderStore()
    {
        Add(new Order(1001, "alice", OrderStatus.Pending, [new("BOOK-1", 2, 12.50m)], "1 Alice Street, Springfield"));
        Add(new Order(1002, "alice", OrderStatus.Shipped, [new("MUG-7", 1, 8.00m)], "1 Alice Street, Springfield"));
        Add(new Order(1003, "bob", OrderStatus.Pending, [new("LAMP-3", 1, 45.00m)], "9 Bob Road, Shelbyville"));
    }

    public void Add(Order order) => _orders[order.Id] = order;

    public Order? Find(int id) => _orders.TryGetValue(id, out var order) ? order : null;

    public IReadOnlyList<Order> All() => _orders.Values.OrderBy(o => o.Id).ToList();

    /// <summary>Replaces the order if it still equals <paramref name="expected"/>.</summary>
    public bool TryUpdate(Order expected, Order updated) => _orders.TryUpdate(expected.Id, updated, expected);
}
