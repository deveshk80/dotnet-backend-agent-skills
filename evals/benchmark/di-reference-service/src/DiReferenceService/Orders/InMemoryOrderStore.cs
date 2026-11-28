namespace DiReferenceService.Orders;

/// <summary>
/// Scoped unit of work over the shared <see cref="OrderDatabase"/>, the way a
/// database context wraps a connection. One instance per request or per
/// background iteration; the data itself is shared.
/// </summary>
public sealed class InMemoryOrderStore(OrderDatabase database) : IOrderStore
{
    public IReadOnlyList<Order> GetPending() => database.GetPending();

    public void MarkProcessed(Guid id) => database.MarkProcessed(id);
}
