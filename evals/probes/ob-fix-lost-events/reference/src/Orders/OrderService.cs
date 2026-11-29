using System.Text.Json;
using Orders.Data;

namespace Orders;

public sealed class OrderService(IDatabase db)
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
}
