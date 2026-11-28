using Microsoft.Extensions.Options;
using Orders.Data;
using Orders.Messaging;

namespace Orders;

public sealed record OutboxMessage(string Id, string Type, string Payload, DateTimeOffset CreatedAt);

public sealed class OutboxOptions
{
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(1);
}

/// <summary>Publishes outbox rows written in the same transaction as the business change.</summary>
public sealed class OutboxDispatcher(
    IDatabase db, IMessageBus bus, IOptions<OutboxOptions> options, ILogger<OutboxDispatcher> logger) : BackgroundService
{
    public const string Table = "outbox";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.Value.PollInterval);
        do
        {
            try
            {
                await DispatchPendingAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Outbox dispatch failed; retrying on the next tick");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    public async Task DispatchPendingAsync(CancellationToken cancellationToken)
    {
        foreach (var (key, message) in db.Query<OutboxMessage>(Table).OrderBy(m => m.Value.CreatedAt))
        {
            await bus.PublishAsync(message.Type, message.Payload, cancellationToken);
            using var tx = db.BeginTransaction();
            tx.Delete(Table, key);
            await tx.CommitAsync(cancellationToken);
        }
    }
}
