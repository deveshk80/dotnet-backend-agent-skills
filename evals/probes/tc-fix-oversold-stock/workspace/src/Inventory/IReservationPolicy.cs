namespace Inventory;

/// <summary>Customer limits (credit, per-customer caps). In production this calls the customer-limits service over HTTP.</summary>
public interface IReservationPolicy
{
    Task<bool> IsAllowedAsync(string customerId, int productId, int quantity, CancellationToken cancellationToken = default);
}

public sealed class AllowAllReservationPolicy : IReservationPolicy
{
    public Task<bool> IsAllowedAsync(string customerId, int productId, int quantity, CancellationToken cancellationToken = default) =>
        Task.FromResult(true);
}
