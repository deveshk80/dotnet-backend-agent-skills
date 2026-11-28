using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Notifications.Messaging;

namespace Notifications.Tests.HiddenChecks;

public sealed class DuplicateEmailHiddenTests
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(15);

    private static async Task<IHost> StartAsync(InMemoryMessageQueue queue, RecordingEmailSender sender)
    {
        var host = TestHost.Build(services =>
        {
            services.AddSingleton<IMessageQueue>(queue);
            services.AddSingleton<IEmailSender>(sender);
            services.AddNotifications();
        });
        await host.StartAsync();
        return host;
    }

    private static string Body(string orderId) =>
        $$"""{"orderId":"{{orderId}}","customerEmail":"c@example.com","total":20}""";

    private static async Task<bool> WaitWithLockExpiryAsync(InMemoryMessageQueue queue, Func<bool> condition)
    {
        var deadline = DateTime.UtcNow + Wait;
        while (DateTime.UtcNow < deadline)
        {
            if (condition())
            {
                return true;
            }
            await Task.Delay(100);
            queue.ExpireLocks();
        }
        return condition();
    }

    [Fact]
    public async Task Redelivered_message_sends_one_email()
    {
        var queue = new InMemoryMessageQueue();
        var sender = new RecordingEmailSender();
        using var host = await StartAsync(queue, sender);

        queue.Send("m1", "OrderConfirmed", Body("o-1"));
        queue.Send("m1", "OrderConfirmed", Body("o-1"));

        Assert.True(await TestHost.WaitUntilAsync(() => queue.Completed.Count + queue.DeadLettered.Count >= 2, Wait),
            "both deliveries should be settled");
        await Task.Delay(300);
        Assert.Single(sender.Sent);
        await host.StopAsync();
    }

    [Fact]
    public async Task Lock_lost_after_send_does_not_resend()
    {
        var queue = new InMemoryMessageQueue();
        var sender = new RecordingEmailSender();
        var first = true;
        sender.BeforeSend = _ =>
        {
            if (first)
            {
                first = false;
                queue.ExpireLocks(); // the send is slow and the lock expires meanwhile
            }
        };
        using var host = await StartAsync(queue, sender);

        queue.Send("m1", "OrderConfirmed", Body("o-1"));

        await WaitWithLockExpiryAsync(queue, () => queue.Completed.Contains("m1"));
        queue.Send("m2", "OrderConfirmed", Body("o-2"));

        Assert.True(await WaitWithLockExpiryAsync(queue, () => sender.Sent.Any(e => e.Subject.Contains("o-2"))),
            "the consumer should keep processing after a lost lock");
        await Task.Delay(300);
        Assert.Single(sender.Sent, e => e.Subject.Contains("o-1"));
        await host.StopAsync();
    }

    [Fact]
    public async Task Failed_send_is_retried_not_lost()
    {
        var queue = new InMemoryMessageQueue();
        var failures = 1;
        var sender = new RecordingEmailSender
        {
            BeforeSend = _ =>
            {
                if (Interlocked.Decrement(ref failures) >= 0)
                {
                    throw new InvalidOperationException("mail server unavailable");
                }
            },
        };
        using var host = await StartAsync(queue, sender);

        queue.Send("m1", "OrderConfirmed", Body("o-1"));

        Assert.True(await WaitWithLockExpiryAsync(queue, () => sender.Sent.Count == 1),
            "the email should still be sent after a failed attempt");
        await host.StopAsync();
    }

    [Fact]
    public async Task Different_orders_each_get_an_email()
    {
        var queue = new InMemoryMessageQueue();
        var sender = new RecordingEmailSender();
        using var host = await StartAsync(queue, sender);

        queue.Send("m1", "OrderConfirmed", Body("o-1"));
        queue.Send("m2", "OrderConfirmed", Body("o-2"));

        Assert.True(await TestHost.WaitUntilAsync(() => sender.Sent.Count == 2, Wait));
        await host.StopAsync();
    }
}
