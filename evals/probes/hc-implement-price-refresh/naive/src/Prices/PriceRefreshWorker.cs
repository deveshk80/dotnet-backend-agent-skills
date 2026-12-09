using Microsoft.Extensions.Options;

namespace Prices;

public sealed class PriceRefreshWorker(
    SupplierClient supplier,
    IPriceStore store,
    IOptions<SupplierOptions> options,
    ILogger<PriceRefreshWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var prices = await supplier.GetPricesAsync(stoppingToken);
                await store.ReplaceAllAsync(prices, stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(ex, "Price refresh failed");
            }
            try
            {
                await Task.Delay(options.Value.RefreshInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }
}
