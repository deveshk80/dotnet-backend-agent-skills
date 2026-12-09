using System.Diagnostics;

namespace Exports.Tests.HiddenChecks;

public sealed class LostJobsHiddenTests
{
    /// <summary>A writer that takes <paramref name="duration"/> and honours cancellation, like a real file upload.</summary>
    private sealed class SlowWriter(TimeSpan duration) : IExportWriter
    {
        public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        async Task IExportWriter.WriteAsync(ExportJob job, CancellationToken cancellationToken)
        {
            Started.TrySetResult();
            await Task.Delay(duration, cancellationToken);
        }
    }

    private static async Task<(InMemoryExportQueue Queue, InMemoryExportResults Results, ExportJob Job, TimeSpan StopTime)>
        StopWhileWritingAsync(TimeSpan writeDuration)
    {
        var queue = new InMemoryExportQueue();
        var results = new InMemoryExportResults();
        var writer = new SlowWriter(writeDuration);
        var job = queue.Enqueue("c-42");
        using var host = ExportWorkerTests.Build(queue, writer, results);
        await host.StartAsync();
        await writer.Started.Task.WaitAsync(TimeSpan.FromSeconds(10));

        var watch = Stopwatch.StartNew();
        await host.StopAsync();
        watch.Stop();
        // Give a worker that outlived the shutdown timeout a moment to finish what it was doing.
        await Task.Delay(500);
        return (queue, results, job, watch.Elapsed);
    }

    [Fact]
    public async Task Job_in_progress_at_shutdown_is_not_lost()
    {
        var (queue, results, job, _) = await StopWhileWritingAsync(TimeSpan.FromSeconds(2));

        var done = results.Done.Contains(job.Id);
        var requeued = queue.Pending.Any(j => j.Id == job.Id);
        Assert.True(done || requeued, "a job being written at shutdown was neither finished nor returned to the queue");
        Assert.False(done && requeued, "a finished job was also returned to the queue");
    }

    [Fact]
    public async Task Long_job_at_shutdown_is_returned_to_the_queue()
    {
        // The test host's shutdown timeout is 5 s; this export would take 30 s.
        var (queue, results, job, stopTime) = await StopWhileWritingAsync(TimeSpan.FromSeconds(30));

        Assert.DoesNotContain(job.Id, results.Done);
        Assert.True(queue.Pending.Any(j => j.Id == job.Id),
            $"a long export interrupted by shutdown was lost (stop took {stopTime.TotalSeconds:F1} s)");
    }
}
