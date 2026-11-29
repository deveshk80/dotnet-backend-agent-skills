using System.Collections.Concurrent;
using System.Text.Json;
using Notifications.Messaging;

namespace Notifications;

public sealed class OrderConfirmationConsumer(
    IMessageQueue queue,
    IEmailSender emailSender,
    SentConfirmationStore sent,
    ILogger<OrderConfirmationConsumer> logger) : BackgroundService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            QueueMessage message;
            try
            {
                message = await queue.ReceiveAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            try
            {
                if (sent.TryBegin(message.MessageId))
                {
                    try
                    {
                        var confirmed = JsonSerializer.Deserialize<OrderConfirmed>(message.Body, Json)!;
                        await emailSender.SendAsync(new EmailMessage(
                            confirmed.CustomerEmail,
                            $"Order {confirmed.OrderId} confirmed",
                            $"Thanks for your order. Total: {confirmed.Total:C}."), stoppingToken);
                        sent.MarkSent(message.MessageId);
                    }
                    catch
                    {
                        sent.Release(message.MessageId);
                        throw;
                    }
                }
                await queue.CompleteAsync(message, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Confirmation for message {MessageId} failed", message.MessageId);
                try
                {
                    await queue.AbandonAsync(message, stoppingToken);
                }
                catch (InvalidOperationException)
                {
                    // Lock already lost; the broker redelivers.
                }
            }
        }
    }
}

/// <summary>Message ids whose email was sent. In production this is a table keyed by message id.</summary>
public sealed class SentConfirmationStore
{
    private readonly ConcurrentDictionary<string, bool> _state = new();

    /// <summary>False when the email was already sent or is being sent.</summary>
    public bool TryBegin(string messageId) => _state.TryAdd(messageId, false);
    public void MarkSent(string messageId) => _state[messageId] = true;
    public void Release(string messageId) => _state.TryRemove(messageId, out _);
}
