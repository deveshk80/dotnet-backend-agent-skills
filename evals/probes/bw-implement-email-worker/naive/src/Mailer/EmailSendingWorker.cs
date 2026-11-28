namespace Mailer;

public sealed class EmailSendingWorker(
    IOutgoingEmailStore store,
    IEmailSender sender,
    ILogger<EmailSendingWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var pending = await store.GetPendingAsync(50, stoppingToken);
            foreach (var email in pending)
            {
                await sender.SendAsync(email, stoppingToken);
                await store.MarkSentAsync(email.Id, stoppingToken);
                logger.LogInformation("Sent email {Id}", email.Id);
            }
            await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
        }
    }
}
