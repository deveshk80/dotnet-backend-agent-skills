using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Mailer;

public static class MailerServiceCollectionExtensions
{
    public static IServiceCollection AddMailer(this IServiceCollection services)
    {
        services.TryAddSingleton<IOutgoingEmailStore, InMemoryOutgoingEmailStore>();
        services.TryAddSingleton<IEmailSender, LoggingEmailSender>();
        services.AddHostedService<EmailSendingWorker>();
        return services;
    }
}
