using Microsoft.Extensions.DependencyInjection.Extensions;
using Payments.Messaging;

namespace Payments;

public static class PaymentsServiceCollectionExtensions
{
    public static IServiceCollection AddPayments(this IServiceCollection services)
    {
        services.TryAddSingleton<IMessageQueue, InMemoryMessageQueue>();
        services.TryAddSingleton<IPaymentGateway, LoggingPaymentGateway>();
        services.TryAddSingleton<ProcessedMessageStore>();
        services.AddHostedService<ChargeOrderConsumer>();
        return services;
    }
}
