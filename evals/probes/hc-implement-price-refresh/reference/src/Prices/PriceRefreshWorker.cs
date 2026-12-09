using System.Net.Http.Json;
using Microsoft.Extensions.Options;

namespace Prices;

/// <summary>
/// Long-lived worker: creates an HttpClient from the factory for each refresh, so the factory can
/// rotate handlers (and pick up DNS changes) instead of one client living as long as the process.
/// </summary>
public sealed class PriceRefreshWorker(
    IHttpClientFactory httpClientFactory,
    IPriceStore store,
    IOptions<SupplierOptions> options,
    ILogger<PriceRefreshWorker> logger) : BackgroundService
{
    public const string ClientName = "supplier";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.Value.RefreshInterval);
        try
        {
            do
            {
                try
                {
                    var client = httpClientFactory.CreateClient(ClientName);
                    var prices = await client.GetFromJsonAsync<List<SupplierPrice>>("prices", stoppingToken) ?? [];
                    await store.ReplaceAllAsync(prices, stoppingToken);
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogWarning(ex, "Price refresh failed; keeping the previous price list");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }
}
