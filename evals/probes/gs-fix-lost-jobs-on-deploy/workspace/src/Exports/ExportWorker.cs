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
                await writer.WriteAsync(job, stoppingToken);
                await results.MarkDoneAsync(job.Id, stoppingToken);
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
