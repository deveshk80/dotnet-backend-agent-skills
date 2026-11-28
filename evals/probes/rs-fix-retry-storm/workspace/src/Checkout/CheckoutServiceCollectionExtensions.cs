namespace Checkout;

public static class CheckoutServiceCollectionExtensions
{
    public static IHttpClientBuilder AddInventoryClient(this IServiceCollection services, Uri baseAddress)
    {
        var builder = services.AddHttpClient<InventoryClient>(client => client.BaseAddress = baseAddress);
        builder.AddStandardResilienceHandler(options =>
        {
            options.Retry.Delay = TimeSpan.FromMilliseconds(200);
        });
        return builder;
    }

    public static IServiceCollection AddCheckout(this IServiceCollection services)
    {
        services.AddTransient<CheckoutService>();
        return services;
    }
}
