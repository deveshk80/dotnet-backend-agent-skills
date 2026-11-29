namespace Inventory.Client;

public static class InventoryServiceCollectionExtensions
{
    public static IHttpClientBuilder AddInventoryClient(this IServiceCollection services, Uri baseAddress)
    {
        var builder = services.AddHttpClient<InventoryClient>(client => client.BaseAddress = baseAddress);
        // Retries transient failures (5xx, 408, 429, timeouts) with jittered backoff,
        // per-attempt and total timeouts, and a circuit breaker.
        builder.AddStandardResilienceHandler();
        return builder;
    }
}
