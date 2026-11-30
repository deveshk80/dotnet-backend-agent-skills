namespace Booking;

/// <summary>Card payments. In production this calls the payment provider over HTTP.</summary>
public interface IPaymentGateway
{
    /// <summary>Reserves <paramref name="amount"/> on the customer's card and returns a hold id. Throws if the card is declined.</summary>
    Task<string> HoldAsync(string customerId, decimal amount, CancellationToken cancellationToken = default);

    /// <summary>Releases a hold that will not be used. Releasing an unknown or already released hold does nothing.</summary>
    Task ReleaseAsync(string holdId, CancellationToken cancellationToken = default);
}

public sealed class FakePaymentGateway : IPaymentGateway
{
    public Task<string> HoldAsync(string customerId, decimal amount, CancellationToken cancellationToken = default) =>
        Task.FromResult($"hold-{Guid.NewGuid():N}");

    public Task ReleaseAsync(string holdId, CancellationToken cancellationToken = default) => Task.CompletedTask;
}
