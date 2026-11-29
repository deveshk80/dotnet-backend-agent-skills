namespace Payments;

public interface IPaymentGateway
{
    /// <summary>Charges the customer for the order. Each call creates a new charge.</summary>
    Task ChargeAsync(string orderId, decimal amount, CancellationToken cancellationToken);
}

/// <summary>Development gateway: logs instead of charging.</summary>
public sealed class LoggingPaymentGateway(ILogger<LoggingPaymentGateway> logger) : IPaymentGateway
{
    public Task ChargeAsync(string orderId, decimal amount, CancellationToken cancellationToken)
    {
        logger.LogInformation("Charged {Amount} for order {OrderId}", amount, orderId);
        return Task.CompletedTask;
    }
}
