using System.Text.Json;
using Orders.Data;
using Orders.Messaging;

namespace Orders;

public sealed class OrderService(IDatabase db, IMessageBus bus, ILogger<OrderService> logger)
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

        var payload = JsonSerializer.Serialize(new OrderPlaced(id, customerId, total), Json);
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await bus.PublishAsync("OrderPlaced", payload, cancellationToken);
                break;
            }
            catch (MessageBusUnavailableException ex) when (attempt < 3)
            {
                logger.LogWarning(ex, "Publish attempt {Attempt} failed", attempt);
                await Task.Delay(100 * attempt, cancellationToken);
            }
            catch (MessageBusUnavailableException ex)
            {
                logger.LogError(ex, "Giving up publishing OrderPlaced for {OrderId}", id);
                break;
            }
        }
        return id;
    }
}
