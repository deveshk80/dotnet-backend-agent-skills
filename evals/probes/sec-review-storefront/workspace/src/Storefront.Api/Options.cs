namespace Storefront.Api;

public sealed class PaymentProviderOptions
{
    public string ApiKey { get; set; } = "";
}

public sealed class InvoiceOptions
{
    public string Directory { get; set; } = "invoices";
}
