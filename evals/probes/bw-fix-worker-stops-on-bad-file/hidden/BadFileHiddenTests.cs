using System.Diagnostics;

namespace Catalog.Import.Tests.HiddenChecks;

public sealed class BadFileHiddenTests
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);
    private const string Good = "sku-1,Kettle,24.99";
    private const string Bad = "sku-9,Broken";

    private sealed class FlakyStore(int failures) : IProductStore
    {
        private int _failures = failures;
        public InMemoryProductStore Inner { get; } = new();

        public Task UpsertAsync(Product product, CancellationToken cancellationToken)
        {
            if (Interlocked.Decrement(ref _failures) >= 0)
            {
                throw new TimeoutException("catalog database timeout");
            }
            return Inner.UpsertAsync(product, cancellationToken);
        }
    }

    [Fact]
    public async Task Bad_file_does_not_stop_later_imports()
    {
        var inbox = new InMemoryFileInbox();
        inbox.Add("bad.csv", Bad);
        inbox.Add("good-1.csv", Good);
        using var host = ImportWorkerTests.Build(inbox, new InMemoryProductStore());
        await host.StartAsync();

        Assert.True(await TestHost.WaitUntilAsync(() => inbox.Imported.Contains("good-1.csv"), Wait),
            "a good file next to a bad one should be imported");
        inbox.Add("good-2.csv", "sku-2,Toaster,39.50");
        Assert.True(await TestHost.WaitUntilAsync(() => inbox.Imported.Contains("good-2.csv"), Wait),
            "files arriving after the bad one should still be imported");
        await host.StopAsync();
    }

    [Fact]
    public async Task Bad_file_is_moved_to_failed()
    {
        var inbox = new InMemoryFileInbox();
        inbox.Add("bad.csv", Bad);
        using var host = ImportWorkerTests.Build(inbox, new InMemoryProductStore());
        await host.StartAsync();

        Assert.True(await TestHost.WaitUntilAsync(() => inbox.Failed.ContainsKey("bad.csv"), Wait),
            "a malformed file should be set aside, not retried on every poll");
        await host.StopAsync();
    }

    [Fact]
    public async Task Stop_is_prompt()
    {
        var inbox = new InMemoryFileInbox();
        using var host = ImportWorkerTests.Build(inbox, new InMemoryProductStore());
        await host.StartAsync();
        await Task.Delay(200);

        var watch = Stopwatch.StartNew();
        await host.StopAsync();

        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(3), $"stop took {watch.Elapsed}");
    }

    [Fact]
    public async Task Advisory_transient_store_failure_does_not_fail_the_file()
    {
        var inbox = new InMemoryFileInbox();
        var store = new FlakyStore(failures: 1);
        inbox.Add("good.csv", Good);
        using var host = ImportWorkerTests.Build(inbox, store);
        await host.StartAsync();

        Assert.True(await TestHost.WaitUntilAsync(() => inbox.Imported.Contains("good.csv"), Wait),
            "a good file should be imported after a transient database error, not moved to failed");
        await host.StopAsync();
    }
}
