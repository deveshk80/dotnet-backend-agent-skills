using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Mailer.Tests;

public sealed class EmailWorkerTests
{
    internal static IHost Build(IOutgoingEmailStore store, IEmailSender sender) =>
        TestHost.Build(services =>
        {
            services.AddSingleton(store);
            services.AddSingleton(sender);
            services.AddMailer();
        });

    [Fact]
    public async Task Pending_email_is_sent_and_marked_sent()
    {
        var store = new InMemoryOutgoingEmailStore();
        var sender = new RecordingSender();
        var email = store.Enqueue("a@example.com", "Welcome", "Hello");
        using var host = Build(store, sender);
        await host.StartAsync();

        Assert.True(await TestHost.WaitUntilAsync(() => store.Sent.Contains(email.Id), TimeSpan.FromSeconds(15)));
        Assert.Single(sender.Sent);
        await host.StopAsync();
    }
}
