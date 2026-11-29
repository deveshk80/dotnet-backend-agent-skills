using Microsoft.Extensions.DependencyInjection.Extensions;
using Notifications.Messaging;

namespace Notifications;

public static class NotificationsServiceCollectionExtensions
{
    public static IServiceCollection AddNotifications(this IServiceCollection services)
    {
        services.TryAddSingleton<IMessageQueue, InMemoryMessageQueue>();
        services.TryAddSingleton<IEmailSender, LoggingEmailSender>();
        services.TryAddSingleton<SentConfirmationStore>();
        services.AddHostedService<OrderConfirmationConsumer>();
        return services;
    }
}
