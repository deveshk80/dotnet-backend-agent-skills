namespace DiReferenceService.Orders;

/// <summary>
/// Shared synthetic order data for the whole process, standing in for a
/// database. Registered as a singleton; access is synchronized because the
/// background worker and request handlers use it concurrently.
/// </summary>
public sealed class OrderDatabase
{
    private readonly object _gate = new();

    private readonly List<Order> _orders =
    [
        new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Synthetic Customer A", 120.50m, false),
        new(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Synthetic Customer B", 80.00m, false),
        new(Guid.Parse("33333333-3333-3333-3333-333333333333"), "Synthetic Customer C", 45.25m, false),
    ];

    public IReadOnlyList<Order> GetPending()
    {
        lock (_gate)
        {
            return _orders.Where(order => !order.Processed).ToArray();
        }
    }

    public void MarkProcessed(Guid id)
    {
        lock (_gate)
        {
            var index = _orders.FindIndex(order => order.Id == id);
            if (index >= 0)
            {
                _orders[index] = _orders[index] with { Processed = true };
            }
        }
    }
}
