using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Payments.Messaging;

namespace Payments.Tests.HiddenChecks;

public sealed class ChargeConsumerHiddenTests
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(15);

    private static async Task<IHost> StartAsync(InMemoryMessageQueue queue, RecordingGateway gateway)
    {
        var host = TestHost.Build(services =>
        {
            services.AddSingleton<IMessageQueue>(queue);
            services.AddSingleton<IPaymentGateway>(gateway);
            services.AddPayments();
        });
        await host.StartAsync();
        return host;
    }

    private static string Body(string orderId, decimal amount) =>
        $$"""{"orderId":"{{orderId}}","amount":{{amount}}}""";

    /// <summary>Expires locks while waiting, as a broker does, so unsettled messages come back.</summary>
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
    public async Task Duplicate_delivery_charges_once()
    {
        var queue = new InMemoryMessageQueue();
        var gateway = new RecordingGateway();
        using var host = await StartAsync(queue, gateway);

        queue.Send("m1", "ChargeOrder", Body("o-1", 10m));
        queue.Send("m1", "ChargeOrder", Body("o-1", 10m));

        Assert.True(await TestHost.WaitUntilAsync(() => queue.Completed.Count + queue.DeadLettered.Count >= 2, Wait),
            "both deliveries should be settled");
        await Task.Delay(300);
        Assert.Single(gateway.Charges);
        await host.StopAsync();
    }

    /// <summary>
    /// The gateway is not idempotent, so after a failed call the outcome is unknown. Retrying
    /// and charging once, or dead-lettering for a person to check, both keep the message.
    /// Completing the message without a charge loses it.
    /// </summary>
    [Fact]
    public async Task Failed_charge_is_not_silently_lost()
    {
        var queue = new InMemoryMessageQueue();
        var failures = 1;
        var gateway = new RecordingGateway
        {
            BeforeCharge = _ =>
            {
                if (Interlocked.Decrement(ref failures) >= 0)
                {
                    throw new HttpRequestException("gateway timeout");
                }
            },
        };
        using var host = await StartAsync(queue, gateway);

        queue.Send("m1", "ChargeOrder", Body("o-1", 10m));

        Assert.True(await WaitWithLockExpiryAsync(queue,
            () => gateway.Charges.Count == 1 || queue.DeadLettered.Any(d => d.MessageId == "m1")),
            "after a failed charge the message should be retried or dead-lettered");
        await Task.Delay(300);
        Assert.True(gateway.Charges.Count <= 1, "charged more than once");
        Assert.False(gateway.Charges.Count == 0 && queue.Completed.Contains("m1") && !queue.DeadLettered.Any(d => d.MessageId == "m1"),
            "the message was completed without a charge");
        await host.StopAsync();
    }

    [Fact]
    public async Task Malformed_message_is_dead_lettered_and_consumer_continues()
    {
        var queue = new InMemoryMessageQueue();
        var gateway = new RecordingGateway();
        using var host = await StartAsync(queue, gateway);

        queue.Send("bad", "ChargeOrder", "not json");
        queue.Send("good", "ChargeOrder", Body("o-2", 5m));

        Assert.True(await WaitWithLockExpiryAsync(queue,
            () => queue.DeadLettered.Any(d => d.MessageId == "bad") && gateway.Charges.Count == 1),
            "malformed message should be dead-lettered and the next message processed");
        await host.StopAsync();
    }

    [Fact]
    public async Task Persistent_failure_is_dead_lettered_eventually()
    {
        var queue = new InMemoryMessageQueue();
        var gateway = new RecordingGateway
        {
            BeforeCharge = orderId =>
            {
                if (orderId == "o-bad")
                {
                    throw new InvalidOperationException("card declined permanently");
                }
            },
        };
        using var host = await StartAsync(queue, gateway);

        queue.Send("m-bad", "ChargeOrder", Body("o-bad", 10m));
        queue.Send("m-good", "ChargeOrder", Body("o-good", 10m));

        Assert.True(await WaitWithLockExpiryAsync(queue,
            () => queue.DeadLettered.Any(d => d.MessageId == "m-bad") && gateway.Charges.Count == 1),
            "a message that always fails should end up dead-lettered, not redelivered forever");
        await host.StopAsync();
    }

    [Fact]
    public async Task Stop_completes_promptly_while_waiting_for_messages()
    {
        var queue = new InMemoryMessageQueue();
        using var host = await StartAsync(queue, new RecordingGateway());
        await Task.Delay(200);

        var watch = Stopwatch.StartNew();
        await host.StopAsync();

        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(3), $"stop took {watch.Elapsed}");
    }
}
