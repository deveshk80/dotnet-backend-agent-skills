using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Prices;

public static class PricesServiceCollectionExtensions
{
    public static IServiceCollection AddPrices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SupplierOptions>(configuration.GetSection("Supplier"));
        services.TryAddSingleton<IPriceStore, InMemoryPriceStore>();
        return services;
    }
}
