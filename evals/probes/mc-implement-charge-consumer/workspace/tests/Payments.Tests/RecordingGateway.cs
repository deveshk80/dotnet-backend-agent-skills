using System.Collections.Concurrent;

namespace Payments.Tests;

internal sealed class RecordingGateway : IPaymentGateway
{
    private readonly ConcurrentQueue<(string OrderId, decimal Amount)> _charges = new();

    /// <summary>Called before each charge; throw from it to simulate a gateway failure.</summary>
    public Action<string>? BeforeCharge { get; set; }

    public IReadOnlyCollection<(string OrderId, decimal Amount)> Charges => _charges.ToArray();

    public Task ChargeAsync(string orderId, decimal amount, CancellationToken cancellationToken)
    {
        BeforeCharge?.Invoke(orderId);
        _charges.Enqueue((orderId, amount));
        return Task.CompletedTask;
    }
}
