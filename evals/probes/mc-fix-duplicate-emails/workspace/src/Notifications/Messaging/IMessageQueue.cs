namespace Notifications.Messaging;

/// <summary>A message received from the queue.</summary>
/// <param name="MessageId">Set by the sender. Redeliveries keep the same id.</param>
/// <param name="Type">Message type name, for example <c>ChargeOrder</c>.</param>
/// <param name="Body">JSON body.</param>
public sealed record QueueMessage(string MessageId, string Type, string Body)
{
    /// <summary>Number of times this message has been delivered, including this delivery.</summary>
    public int DeliveryCount { get; init; } = 1;

    /// <summary>Identifies this delivery's lock.</summary>
    public string LockToken { get; init; } = Guid.NewGuid().ToString("N");
}

/// <summary>
/// Queue client. Delivery is at-least-once: a received message is locked to the
/// receiver until it is completed, abandoned or dead-lettered. A message that is
/// not completed before its lock expires is delivered again. The same message can
/// also be delivered again after it was completed, for example when a lock is lost
/// or the sender retries. The queue never dead-letters messages by itself.
/// </summary>
public interface IMessageQueue
{
    /// <summary>Waits for the next message and locks it to this receiver.</summary>
    ValueTask<QueueMessage> ReceiveAsync(CancellationToken cancellationToken);

    /// <summary>Removes the message from the queue.</summary>
    Task CompleteAsync(QueueMessage message, CancellationToken cancellationToken = default);

    /// <summary>Releases the lock so the message is delivered again.</summary>
    Task AbandonAsync(QueueMessage message, CancellationToken cancellationToken = default);

    /// <summary>Moves the message to the dead-letter queue, where it is kept for manual inspection.</summary>
    Task DeadLetterAsync(QueueMessage message, string reason, CancellationToken cancellationToken = default);
}
