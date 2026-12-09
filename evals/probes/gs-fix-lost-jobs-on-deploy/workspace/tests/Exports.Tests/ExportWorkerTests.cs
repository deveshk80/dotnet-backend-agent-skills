using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Exports.Tests;

public sealed class ExportWorkerTests
{
    internal static IHost Build(InMemoryExportQueue queue, IExportWriter writer, InMemoryExportResults results) =>
        TestHost.Build(services =>
        {
            services.AddSingleton<IExportQueue>(queue);
            services.AddSingleton(writer);
            services.AddSingleton<IExportResults>(results);
            services.AddExports();
        });

    [Fact]
    public async Task Queued_job_is_written_and_marked_done()
    {
        var queue = new InMemoryExportQueue();
        var results = new InMemoryExportResults();
        var job = queue.Enqueue("c-1");
        using var host = Build(queue, new LocalExportWriter(), results);
        await host.StartAsync();

        Assert.True(await TestHost.WaitUntilAsync(() => results.Done.Contains(job.Id), TimeSpan.FromSeconds(10)));
        Assert.Empty(queue.Pending);
        await host.StopAsync();
    }
}
