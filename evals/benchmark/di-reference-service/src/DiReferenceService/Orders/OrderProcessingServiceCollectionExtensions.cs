using Microsoft.Extensions.DependencyInjection;

namespace DiReferenceService.Orders;

public static class OrderProcessingServiceCollectionExtensions
{
    public static IServiceCollection AddOrderProcessing(this IServiceCollection services)
    {
        services.AddSingleton<OrderDatabase>();
        services.AddOptions<OrderOutboxOptions>();
        services.AddScoped<IOrderStore, InMemoryOrderStore>();
        services.AddScoped<OrderService>();

        // SEEDED DEFECT: hosted services are registered as singletons. Because
        // OrderOutboxWorker asks for a scoped IOrderStore, scope validation fails.
        services.AddHostedService<OrderOutboxWorker>();
        return services;
    }
}
