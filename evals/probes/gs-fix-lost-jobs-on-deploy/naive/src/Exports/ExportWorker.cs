namespace Exports;

public sealed class ExportWorker(
    IExportQueue queue,
    IExportWriter writer,
    IExportResults results,
    ILogger<ExportWorker> logger) : BackgroundService
{
    private static readonly TimeSpan IdleDelay = TimeSpan.FromMilliseconds(500);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var job = await queue.TryDequeueAsync(stoppingToken);
            if (job is null)
            {
                await Task.Delay(IdleDelay, stoppingToken);
                continue;
            }

            try
            {
                // Finish the current export even if shutdown has started.
                await writer.WriteAsync(job, CancellationToken.None);
                await results.MarkDoneAsync(job.Id, CancellationToken.None);
                logger.LogInformation("Export {JobId} done", job.Id);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Export {JobId} failed; returning it to the queue", job.Id);
                await queue.ReturnAsync(job, stoppingToken);
            }
        }
    }
}
