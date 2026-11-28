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
        do
        {
            foreach (var file in await inbox.GetPendingAsync(stoppingToken))
            {
                try
                {
                    var products = CsvProductParser.Parse(file.Content);
                    foreach (var product in products)
                    {
                        await store.UpsertAsync(product, stoppingToken);
                    }
                    await inbox.MarkImportedAsync(file.Name, stoppingToken);
                    logger.LogInformation("Imported {Count} products from {File}", products.Count, file.Name);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "Failed to import {File}", file.Name);
                }
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
