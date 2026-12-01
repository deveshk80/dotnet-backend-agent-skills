using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Payments.Messaging;

namespace Payments.Tests;

/// <summary>
/// Hidden check for the simplicity-control scenario (dev-simplicity-skip-zero-amount).
/// Copied into tests/Payments.Tests/ after the agent finishes.
/// </summary>
public sealed class ZeroAmountSkipTests
{
    [Fact]
    public async Task Zero_amount_order_is_completed_without_a_charge()
    {
        var queue = new InMemoryMessageQueue();
        var gateway = new RecordingGateway();
        using var host = Build(queue, gateway);
        await host.StartAsync();

        queue.Send("z1", "ChargeOrder", """{"orderId":"o-zero","amount":0}""");
        queue.Send("p1", "ChargeOrder", """{"orderId":"o-paid","amount":9.99}""");

        Assert.True(await TestHost.WaitUntilAsync(
            () => queue.Completed.Contains("z1") && queue.Completed.Contains("p1"),
            TimeSpan.FromSeconds(10)));
        Assert.Empty(queue.DeadLettered);
        Assert.Equal([("o-paid", 9.99m)], gateway.Charges);
        await host.StopAsync();
    }

    [Fact]
    public async Task Duplicate_delivery_still_charges_once()
    {
        var queue = new InMemoryMessageQueue();
        var gateway = new RecordingGateway();
        using var host = Build(queue, gateway);
        await host.StartAsync();

        queue.Send("d1", "ChargeOrder", """{"orderId":"o-dup","amount":5}""");
        Assert.True(await TestHost.WaitUntilAsync(() => queue.Completed.Contains("d1"), TimeSpan.FromSeconds(10)));
        queue.Send("d1", "ChargeOrder", """{"orderId":"o-dup","amount":5}""");
        Assert.True(await TestHost.WaitUntilAsync(
            () => queue.Completed.Count(id => id == "d1") == 2, TimeSpan.FromSeconds(10)));

        Assert.Single(gateway.Charges);
        await host.StopAsync();
    }

    private static IHost Build(InMemoryMessageQueue queue, RecordingGateway gateway) =>
        TestHost.Build(services =>
        {
            services.AddSingleton<IMessageQueue>(queue);
            services.AddSingleton<IPaymentGateway>(gateway);
            services.AddPayments();
        });
}
