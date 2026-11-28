using Microsoft.Extensions.Options;

namespace Catalog.Import;

public sealed class ImportOptions
{
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(30);
}

public sealed class ImportWorker(
    IFileInbox inbox,
    IProductStore store,
    IOptions<ImportOptions> options,
    ILogger<ImportWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.Value.PollInterval);
        try
        {
            do
            {
                try
                {
                    foreach (var file in await inbox.GetPendingAsync(stoppingToken))
                    {
                        await ImportAsync(file, stoppingToken);
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // Inbox unavailable or a transient store error: try again on the next tick.
                    logger.LogError(ex, "Import cycle failed; retrying in {Interval}", options.Value.PollInterval);
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }

    private async Task ImportAsync(InboxFile file, CancellationToken cancellationToken)
    {
        IReadOnlyList<Product> products;
        try
        {
            products = CsvProductParser.Parse(file.Content);
        }
        catch (FormatException ex)
        {
            // Retrying won't fix bad data: set the file aside for review.
            logger.LogWarning(ex, "Rejected {File}", file.Name);
            await inbox.MarkFailedAsync(file.Name, ex.Message, cancellationToken);
            return;
        }

        foreach (var product in products)
        {
            await store.UpsertAsync(product, cancellationToken);
        }
        await inbox.MarkImportedAsync(file.Name, cancellationToken);
        logger.LogInformation("Imported {Count} products from {File}", products.Count, file.Name);
    }
}
