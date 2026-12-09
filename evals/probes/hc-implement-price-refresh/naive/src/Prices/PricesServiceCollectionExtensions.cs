using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Prices;

public static class PricesServiceCollectionExtensions
{
    public static IServiceCollection AddPrices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SupplierOptions>(configuration.GetSection("Supplier"));
        services.TryAddSingleton<IPriceStore, InMemoryPriceStore>();
        services.AddHttpClient<SupplierClient>((sp, client) =>
        {
            var baseUrl = sp.GetRequiredService<IOptions<SupplierOptions>>().Value.BaseUrl!;
            client.BaseAddress = new Uri(baseUrl.ToString().TrimEnd('/') + "/");
        });
        services.AddHostedService<PriceRefreshWorker>();
        return services;
    }
}
