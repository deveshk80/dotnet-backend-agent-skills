namespace DiReferenceService.Orders;

/// <summary>
/// Scoped unit of work. In a production service this would own a database
/// connection or ORM context for one request or one background iteration.
/// </summary>
public interface IOrderStore
{
    IReadOnlyList<Order> GetPending();

    void MarkProcessed(Guid id);
}
