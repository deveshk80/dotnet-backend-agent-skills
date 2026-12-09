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
            ExportJob? job;
            try
            {
                job = await queue.TryDequeueAsync(stoppingToken);
                if (job is null)
                {
                    await Task.Delay(IdleDelay, stoppingToken);
                    continue;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }

            try
            {
                await writer.WriteAsync(job, stoppingToken);
                // The file exists now: record it even if shutdown has started.
                await results.MarkDoneAsync(job.Id, CancellationToken.None);
                logger.LogInformation("Export {JobId} done", job.Id);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation("Shutting down; returning export {JobId} to the queue", job.Id);
                await queue.ReturnAsync(job, CancellationToken.None);
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Export {JobId} failed; returning it to the queue", job.Id);
                await queue.ReturnAsync(job, CancellationToken.None);
            }
        }
    }
}
