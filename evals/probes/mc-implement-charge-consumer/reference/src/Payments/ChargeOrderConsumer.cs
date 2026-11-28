using System.Collections.Concurrent;
using System.Text.Json;
using Payments.Messaging;

namespace Payments;

public sealed class ChargeOrderConsumer(
    IMessageQueue queue,
    IPaymentGateway gateway,
    ProcessedMessageStore processed,
    ILogger<ChargeOrderConsumer> logger) : BackgroundService
{
    private const int MaxDeliveries = 5;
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
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            await HandleAsync(message, stoppingToken);
        }
    }

    private async Task HandleAsync(QueueMessage message, CancellationToken ct)
    {
        try
        {
            if (processed.Contains(message.MessageId))
            {
                await queue.CompleteAsync(message, ct);
                return;
            }

            ChargeOrder? command;
            try
            {
                command = JsonSerializer.Deserialize<ChargeOrder>(message.Body, Json);
            }
            catch (JsonException ex)
            {
                await queue.DeadLetterAsync(message, $"invalid body: {ex.Message}", ct);
                return;
            }
            if (command is null)
            {
                await queue.DeadLetterAsync(message, "empty body", ct);
                return;
            }

            await gateway.ChargeAsync(command.OrderId, command.Amount, ct);
            processed.Add(message.MessageId);
            await queue.CompleteAsync(message, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Lock expires and the broker redelivers.
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Charging message {MessageId} failed (delivery {Count})",
                message.MessageId, message.DeliveryCount);
            try
            {
                if (message.DeliveryCount >= MaxDeliveries)
                {
                    await queue.DeadLetterAsync(message, ex.Message, ct);
                }
                else
                {
                    await queue.AbandonAsync(message, ct);
                }
            }
            catch (Exception settleError)
            {
                logger.LogWarning(settleError, "Could not settle message {MessageId}", message.MessageId);
            }
        }
    }
}

/// <summary>Ids of messages already charged. In production this lives in the payments database.</summary>
public sealed class ProcessedMessageStore
{
    private readonly ConcurrentDictionary<string, byte> _ids = new();
    public bool Contains(string messageId) => _ids.ContainsKey(messageId);
    public void Add(string messageId) => _ids.TryAdd(messageId, 0);
}
