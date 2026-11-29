using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Payments.Messaging;

namespace Payments.Tests;

public sealed class ChargeConsumerTests
{
    [Fact]
    public async Task ChargeOrder_message_charges_the_order_and_is_completed()
    {
        var queue = new InMemoryMessageQueue();
        var gateway = new RecordingGateway();
        using var host = TestHost.Build(services =>
        {
            services.AddSingleton<IMessageQueue>(queue);
            services.AddSingleton<IPaymentGateway>(gateway);
            services.AddPayments();
        });
        await host.StartAsync();

        queue.Send("m1", "ChargeOrder", """{"orderId":"o-1","amount":12.50}""");

        Assert.True(await TestHost.WaitUntilAsync(() => queue.Completed.Contains("m1"), TimeSpan.FromSeconds(10)));
        Assert.Equal([("o-1", 12.50m)], gateway.Charges);
        await host.StopAsync();
    }
}
