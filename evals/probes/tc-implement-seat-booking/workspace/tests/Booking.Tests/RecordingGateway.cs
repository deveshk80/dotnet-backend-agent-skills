using System.Collections.Concurrent;

namespace Booking.Tests;

/// <summary>Records holds and releases. <see cref="Delay"/> simulates the provider's network latency.</summary>
public sealed class RecordingGateway : IPaymentGateway
{
    private int _next;

    public TimeSpan Delay { get; init; } = TimeSpan.Zero;

    public ConcurrentDictionary<string, (string CustomerId, decimal Amount)> Holds { get; } = new();

    public ConcurrentDictionary<string, bool> Released { get; } = new();

    public IEnumerable<string> ActiveHolds => Holds.Keys.Where(id => !Released.ContainsKey(id));

    public async Task<string> HoldAsync(string customerId, decimal amount, CancellationToken cancellationToken = default)
    {
        if (Delay > TimeSpan.Zero) await Task.Delay(Delay, cancellationToken);
        var id = $"hold-{Interlocked.Increment(ref _next)}";
        Holds[id] = (customerId, amount);
        return id;
    }

    public async Task ReleaseAsync(string holdId, CancellationToken cancellationToken = default)
    {
        if (Delay > TimeSpan.Zero) await Task.Delay(Delay, cancellationToken);
        Released[holdId] = true;
    }
}
