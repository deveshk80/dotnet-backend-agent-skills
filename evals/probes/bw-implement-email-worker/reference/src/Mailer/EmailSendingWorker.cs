namespace Mailer;

public sealed class EmailSendingWorker(
    IOutgoingEmailStore store,
    IEmailSender sender,
    ILogger<EmailSendingWorker> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(2);
    private const int BatchSize = 50;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        try
        {
            do
            {
                try
                {
                    foreach (var email in await store.GetPendingAsync(BatchSize, stoppingToken))
                    {
                        try
                        {
                            await sender.SendAsync(email, stoppingToken);
                            await store.MarkSentAsync(email.Id, stoppingToken);
                        }
                        catch (Exception ex) when (ex is not OperationCanceledException)
                        {
                            // Left pending; retried on the next tick.
                            logger.LogWarning(ex, "Sending email {Id} failed", email.Id);
                        }
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "Reading pending emails failed");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }
}
