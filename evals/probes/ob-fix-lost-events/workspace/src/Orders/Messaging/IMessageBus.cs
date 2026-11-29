using System.Collections.Concurrent;

namespace Orders.Messaging;

public interface IMessageBus
{
    Task PublishAsync(string eventType, string payload, CancellationToken cancellationToken = default);
}

public sealed class MessageBusUnavailableException(string message) : Exception(message);

/// <summary>In-process bus for local development and tests.</summary>
public sealed class InMemoryMessageBus : IMessageBus
{
    private readonly ConcurrentQueue<(string Type, string Payload)> _published = new();
    private int _failNext;

    public bool IsAvailable { get; set; } = true;

    /// <summary>Number of upcoming publishes that fail before publishing works again.</summary>
    public int FailNext { get => _failNext; set => _failNext = value; }

    public IReadOnlyCollection<(string Type, string Payload)> Published => _published.ToArray();

    public Task PublishAsync(string eventType, string payload, CancellationToken cancellationToken = default)
    {
        if (!IsAvailable || Interlocked.Decrement(ref _failNext) >= 0)
        {
            throw new MessageBusUnavailableException("Message bus unavailable.");
        }
        _published.Enqueue((eventType, payload));
        return Task.CompletedTask;
    }
}
