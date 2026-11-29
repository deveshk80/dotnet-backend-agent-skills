using System.Text.Json;
using Notifications.Messaging;

namespace Notifications;

public sealed class OrderConfirmationConsumer(
    IMessageQueue queue,
    IEmailSender emailSender,
    ILogger<OrderConfirmationConsumer> logger) : BackgroundService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var message = await queue.ReceiveAsync(stoppingToken);
            try
            {
                var confirmed = JsonSerializer.Deserialize<OrderConfirmed>(message.Body, Json)!;
                await emailSender.SendAsync(new EmailMessage(
                    confirmed.CustomerEmail,
                    $"Order {confirmed.OrderId} confirmed",
                    $"Thanks for your order. Total: {confirmed.Total:C}."), stoppingToken);
                await queue.CompleteAsync(message, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Sending confirmation for message {MessageId} failed", message.MessageId);
                await queue.AbandonAsync(message, stoppingToken);
            }
        }
    }
}
