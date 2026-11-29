using System.Text.Json;
using Orders.Data;
using Orders.Messaging;

namespace Orders;

public sealed class OrderService(IDatabase db, IMessageBus bus)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<string> PlaceOrderAsync(string customerId, decimal total, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(total);
        var id = Guid.NewGuid().ToString("N");

        using var tx = db.BeginTransaction();
        tx.Insert("orders", id, new Order(id, customerId, total, "Placed"));
        var outboxId = Guid.NewGuid().ToString("N");
        tx.Insert(OutboxDispatcher.Table, outboxId, new OutboxMessage(outboxId, "OrderPlaced",
            JsonSerializer.Serialize(new OrderPlaced(id, customerId, total), Json), DateTimeOffset.UtcNow));
        await tx.CommitAsync(cancellationToken);
        return id;
    }

    public async Task CancelOrderAsync(string orderId, string reason, CancellationToken cancellationToken = default)
    {
        var order = db.Find<Order>("orders", orderId)
            ?? throw new KeyNotFoundException($"Order {orderId} not found.");
        if (order.Status == "Cancelled")
        {
            return;
        }

        using var tx = db.BeginTransaction();
        tx.Update("orders", orderId, order with { Status = "Cancelled" });
        await tx.CommitAsync(cancellationToken);

        await bus.PublishAsync("OrderCancelled",
            JsonSerializer.Serialize(new OrderCancelled(orderId, reason), Json), cancellationToken);
    }
}
