namespace Checkout;

public static class CheckoutServiceCollectionExtensions
{
    public static IHttpClientBuilder AddInventoryClient(this IServiceCollection services, Uri baseAddress)
    {
        var builder = services.AddHttpClient<InventoryClient>(client => client.BaseAddress = baseAddress);
        builder.AddStandardResilienceHandler(options =>
        {
            options.Retry.Delay = TimeSpan.FromMilliseconds(200);
            options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(1);
            options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(4);
            // Open the breaker after a handful of failed calls instead of the default 100.
            options.CircuitBreaker.MinimumThroughput = 10;
            options.CircuitBreaker.FailureRatio = 0.5;
        });
        return builder;
    }

    public static IServiceCollection AddCheckout(this IServiceCollection services)
    {
        services.AddTransient<CheckoutService>();
        return services;
    }
}
