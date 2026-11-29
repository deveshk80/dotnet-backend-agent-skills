using Microsoft.Extensions.DependencyInjection.Extensions;
using Orders.Data;
using Orders.Messaging;

namespace Orders;

public static class OrdersServiceCollectionExtensions
{
    public static IServiceCollection AddOrders(this IServiceCollection services)
    {
        services.TryAddSingleton<IDatabase, InMemoryDatabase>();
        services.TryAddSingleton<IMessageBus, InMemoryMessageBus>();
        services.TryAddSingleton<OrderService>();
        services.AddOptions<OutboxOptions>();
        services.AddHostedService<OutboxDispatcher>();
        return services;
    }
}
