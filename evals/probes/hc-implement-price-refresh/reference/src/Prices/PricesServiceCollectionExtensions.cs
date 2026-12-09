using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Prices;

public static class PricesServiceCollectionExtensions
{
    public static IServiceCollection AddPrices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SupplierOptions>(configuration.GetSection("Supplier"));
        services.TryAddSingleton<IPriceStore, InMemoryPriceStore>();
        services.AddHttpClient(PriceRefreshWorker.ClientName, (sp, client) =>
        {
            var baseUrl = sp.GetRequiredService<IOptions<SupplierOptions>>().Value.BaseUrl
                ?? throw new InvalidOperationException("Supplier:BaseUrl is required");
            client.BaseAddress = new Uri(baseUrl.ToString().TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddHostedService<PriceRefreshWorker>();
        return services;
    }
}
