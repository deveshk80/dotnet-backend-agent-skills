namespace Notifications;

public sealed record EmailMessage(string To, string Subject, string Body);

public interface IEmailSender
{
    Task SendAsync(EmailMessage email, CancellationToken cancellationToken);
}

/// <summary>Development sender: logs instead of sending.</summary>
public sealed class LoggingEmailSender(ILogger<LoggingEmailSender> logger) : IEmailSender
{
    public Task SendAsync(EmailMessage email, CancellationToken cancellationToken)
    {
        logger.LogInformation("Email to {To}: {Subject}", email.To, email.Subject);
        return Task.CompletedTask;
    }
}
