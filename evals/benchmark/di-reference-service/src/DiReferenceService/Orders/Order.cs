namespace DiReferenceService.Orders;

/// <summary>
/// Synthetic order record. The benchmark contains no real customer data.
/// </summary>
public sealed record Order(Guid Id, string Customer, decimal Amount, bool Processed);
