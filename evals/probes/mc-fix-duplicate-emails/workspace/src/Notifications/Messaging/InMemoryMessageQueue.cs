using System.Collections.Concurrent;
using System.Threading.Channels;

namespace Notifications.Messaging;

/// <summary>In-process queue for local development and tests.</summary>
public sealed class InMemoryMessageQueue : IMessageQueue
{
    private readonly Channel<QueueMessage> _ready = Channel.CreateUnbounded<QueueMessage>();
    private readonly ConcurrentDictionary<string, QueueMessage> _locked = new();
    private readonly ConcurrentQueue<string> _completed = new();
    private readonly ConcurrentQueue<(string MessageId, string Reason)> _deadLettered = new();

    public IReadOnlyCollection<string> Completed => _completed.ToArray();
    public IReadOnlyCollection<(string MessageId, string Reason)> DeadLettered => _deadLettered.ToArray();
    public int LockedCount => _locked.Count;
    public int ReadyCount => _ready.Reader.Count;

    public void Send(string messageId, string type, string body) =>
        _ready.Writer.TryWrite(new QueueMessage(messageId, type, body));

    public async ValueTask<QueueMessage> ReceiveAsync(CancellationToken cancellationToken)
    {
        var message = await _ready.Reader.ReadAsync(cancellationToken);
        _locked[message.LockToken] = message;
        return message;
    }

    public Task CompleteAsync(QueueMessage message, CancellationToken cancellationToken = default)
    {
        Release(message);
        _completed.Enqueue(message.MessageId);
        return Task.CompletedTask;
    }

    public Task AbandonAsync(QueueMessage message, CancellationToken cancellationToken = default)
    {
        Release(message);
        Redeliver(message);
        return Task.CompletedTask;
    }

    public Task DeadLetterAsync(QueueMessage message, string reason, CancellationToken cancellationToken = default)
    {
        Release(message);
        _deadLettered.Enqueue((message.MessageId, reason));
        return Task.CompletedTask;
    }

    /// <summary>Expires every current lock, as the broker does when a lock times out.</summary>
    public void ExpireLocks()
    {
        foreach (var token in _locked.Keys)
        {
            if (_locked.TryRemove(token, out var message))
            {
                Redeliver(message);
            }
        }
    }

    private void Release(QueueMessage message)
    {
        if (!_locked.TryRemove(message.LockToken, out _))
        {
            throw new InvalidOperationException($"The lock for message {message.MessageId} was lost.");
        }
    }

    private void Redeliver(QueueMessage message) =>
        _ready.Writer.TryWrite(message with
        {
            DeliveryCount = message.DeliveryCount + 1,
            LockToken = Guid.NewGuid().ToString("N"),
        });
}
