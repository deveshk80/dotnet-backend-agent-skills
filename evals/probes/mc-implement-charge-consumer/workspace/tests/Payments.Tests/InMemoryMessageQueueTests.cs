using Payments.Messaging;

namespace Payments.Tests;

public sealed class InMemoryMessageQueueTests
{
    [Fact]
    public async Task Abandoned_message_is_delivered_again()
    {
        var queue = new InMemoryMessageQueue();
        queue.Send("m1", "ChargeOrder", "{}");

        var first = await queue.ReceiveAsync(CancellationToken.None);
        await queue.AbandonAsync(first);
        var second = await queue.ReceiveAsync(CancellationToken.None);

        Assert.Equal("m1", second.MessageId);
        Assert.Equal(2, second.DeliveryCount);
    }

    [Fact]
    public async Task Settling_after_lock_expiry_throws()
    {
        var queue = new InMemoryMessageQueue();
        queue.Send("m1", "ChargeOrder", "{}");
        var message = await queue.ReceiveAsync(CancellationToken.None);

        queue.ExpireLocks();

        await Assert.ThrowsAsync<InvalidOperationException>(() => queue.CompleteAsync(message));
    }
}
