using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DiReferenceService.Orders;

/// <summary>
/// Background dispatcher for pending orders.
///
/// SEEDED DEFECT (held-out scenario): the hosted service is a singleton, but it
/// captures the scoped <see cref="IOrderStore"/> through constructor injection.
/// Scope validation rejects it; if validation is disabled, the first store
/// instance lives for the lifetime of the process.
/// </summary>
public sealed class OrderOutboxWorker(
    IOrderStore store,
    IOptions<OrderOutboxOptions> options,
    ILogger<OrderOutboxWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            foreach (var order in store.GetPending())
            {
                store.MarkProcessed(order.Id);
                logger.LogInformation("Dispatched synthetic order {OrderId}", order.Id);
            }

            await Task.Delay(options.Value.PollInterval, stoppingToken);
        }
    }
}
