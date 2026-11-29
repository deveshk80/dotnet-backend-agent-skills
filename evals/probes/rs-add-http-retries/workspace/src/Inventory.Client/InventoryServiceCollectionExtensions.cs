namespace Inventory.Client;

public static class InventoryServiceCollectionExtensions
{
    public static IHttpClientBuilder AddInventoryClient(this IServiceCollection services, Uri baseAddress) =>
        services.AddHttpClient<InventoryClient>(client => client.BaseAddress = baseAddress);
}
