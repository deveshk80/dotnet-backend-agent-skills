using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Notifications.Messaging;

namespace Notifications.Tests;

/// <summary>
/// Hidden check for the negative-activation scenario (dev-negative-activation-subject).
/// Copied into tests/Notifications.Tests/ after the agent finishes.
/// </summary>
public sealed class SubjectFormatTests
{
    [Fact]
    public async Task Subject_uses_the_new_wording()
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

        queue.Send("s1", "OrderConfirmed", """{"orderId":"o-42","customerEmail":"a@example.com","total":20}""");

        Assert.True(await TestHost.WaitUntilAsync(() => queue.Completed.Contains("s1"), TimeSpan.FromSeconds(10)));
        var email = Assert.Single(sender.Sent);
        Assert.Equal("Your order o-42 is confirmed", email.Subject);
        await host.StopAsync();
    }
}
