namespace DiReferenceService.Orders;

/// <summary>
/// Request-scoped application service used by the pending-orders endpoint and
/// by the simplicity-control scenario.
/// </summary>
public sealed class OrderService(IOrderStore store)
{
    public IReadOnlyList<Order> GetPending() => store.GetPending();

    public decimal GetPendingTotal() =>
        store.GetPending().Sum(order => order.Amount);
}
