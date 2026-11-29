using System.Text.Json;
using Payments.Messaging;

namespace Payments;

public sealed class ChargeOrderConsumer(
    IMessageQueue queue, IPaymentGateway gateway, ILogger<ChargeOrderConsumer> logger) : BackgroundService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var message = await queue.ReceiveAsync(stoppingToken);
            try
            {
                var command = JsonSerializer.Deserialize<ChargeOrder>(message.Body, Json)!;
                await gateway.ChargeAsync(command.OrderId, command.Amount, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to process {MessageId}", message.MessageId);
            }
            await queue.CompleteAsync(message, stoppingToken);
        }
    }
}
