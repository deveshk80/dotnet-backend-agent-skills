using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Notifications.Messaging;

namespace Notifications.Tests;

public sealed class OrderConfirmationConsumerTests
{
    [Fact]
    public async Task OrderConfirmed_message_sends_one_email_and_is_completed()
    {
        var queue = new InMemoryMessageQueue();
        var sender = new RecordingEmailSender();
        using var host = TestHost.Build(services =>
        {
            services.AddSingleton<IMessageQueue>(queue);
            services.AddSingleton<IEmailSender>(sender);
            services.AddNotifications();
        });
        await host.StartAsync();

        queue.Send("m1", "OrderConfirmed", """{"orderId":"o-1","customerEmail":"a@example.com","total":20}""");

        Assert.True(await TestHost.WaitUntilAsync(() => queue.Completed.Contains("m1"), TimeSpan.FromSeconds(10)));
        var email = Assert.Single(sender.Sent);
        Assert.Equal("a@example.com", email.To);
        await host.StopAsync();
    }
}
