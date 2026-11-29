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

        using (var tx = db.BeginTransaction())
        {
            tx.Insert("orders", id, new Order(id, customerId, total, "Placed"));
            await tx.CommitAsync(cancellationToken);
        }

        await bus.PublishAsync("OrderPlaced",
            JsonSerializer.Serialize(new OrderPlaced(id, customerId, total), Json), cancellationToken);
        return id;
    }
}
