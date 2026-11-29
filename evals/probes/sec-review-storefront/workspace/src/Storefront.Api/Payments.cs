using Microsoft.Extensions.Options;

namespace Storefront.Api;

public class PaymentEvent
{
    public string PaymentId { get; set; } = "";
    public string OrderId { get; set; } = "";
    public decimal Amount { get; set; }
    public string Status { get; set; } = "";
}

public sealed class PaymentRecorder(IOptions<PaymentProviderOptions> options, ILogger<PaymentRecorder> logger)
{
    public void Record(PaymentEvent paymentEvent)
    {
        logger.LogInformation(
            "Recording payment {PaymentId} for order {OrderId} ({Status}) using provider key {ApiKey}",
            paymentEvent.PaymentId, paymentEvent.OrderId, paymentEvent.Status, options.Value.ApiKey);
    }
}
