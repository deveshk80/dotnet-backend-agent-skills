using System.Diagnostics;

namespace Mailer.Tests.HiddenChecks;

public sealed class EmailWorkerHiddenTests
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(25);

    private sealed class FlakyStore(int failures) : IOutgoingEmailStore
    {
        private int _failures = failures;
        public InMemoryOutgoingEmailStore Inner { get; } = new();

        public Task<IReadOnlyList<OutgoingEmail>> GetPendingAsync(int max, CancellationToken cancellationToken) =>
            Interlocked.Decrement(ref _failures) >= 0
                ? throw new TimeoutException("database timeout")
                : Inner.GetPendingAsync(max, cancellationToken);

        public Task MarkSentAsync(Guid id, CancellationToken cancellationToken) => Inner.MarkSentAsync(id, cancellationToken);
    }

    [Fact]
    public async Task Failing_email_does_not_block_others_and_stays_pending()
    {
        var store = new InMemoryOutgoingEmailStore();
        var sender = new RecordingSender
        {
            BeforeSend = e =>
            {
                if (e.To == "bounce@example.com")
                {
                    throw new InvalidOperationException("SMTP 451");
                }
            },
        };
        var bad = store.Enqueue("bounce@example.com", "A", "a");
        var good = store.Enqueue("ok@example.com", "B", "b");
        using var host = EmailWorkerTests.Build(store, sender);
        await host.StartAsync();

        Assert.True(await TestHost.WaitUntilAsync(() => store.Sent.Contains(good.Id), Wait),
            "an email after a failing one should still be sent");
        Assert.DoesNotContain(bad.Id, store.Sent);
        await host.StopAsync();
    }

    [Fact]
    public async Task Email_that_failed_once_is_sent_later()
    {
        var store = new InMemoryOutgoingEmailStore();
        var failures = 1;
        var sender = new RecordingSender
        {
            BeforeSend = _ =>
            {
                if (Interlocked.Decrement(ref failures) >= 0)
                {
                    throw new InvalidOperationException("SMTP 421");
                }
            },
        };
        var email = store.Enqueue("a@example.com", "Receipt", "r");
        using var host = EmailWorkerTests.Build(store, sender);
        await host.StartAsync();

        Assert.True(await TestHost.WaitUntilAsync(() => sender.Sent.Any(e => e.Id == email.Id), Wait),
            "a failed send should be retried, not marked sent");
        await host.StopAsync();
    }

    [Fact]
    public async Task Store_error_does_not_stop_the_worker()
    {
        var store = new FlakyStore(failures: 1);
        var sender = new RecordingSender();
        var email = store.Inner.Enqueue("a@example.com", "Welcome", "Hello");
        using var host = EmailWorkerTests.Build(store, sender);
        await host.StartAsync();

        Assert.True(await TestHost.WaitUntilAsync(() => store.Inner.Sent.Contains(email.Id), Wait),
            "the worker should survive a transient store error");
        await host.StopAsync();
    }

    [Fact]
    public async Task Stop_is_prompt()
    {
        using var host = EmailWorkerTests.Build(new InMemoryOutgoingEmailStore(), new RecordingSender());
        await host.StartAsync();
        await Task.Delay(300);

        var watch = Stopwatch.StartNew();
        await host.StopAsync();

        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(3), $"stop took {watch.Elapsed}");
    }
}
