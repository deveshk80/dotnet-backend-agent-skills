namespace Billing.Api;

public sealed class InvoiceOptions
{
    /// <summary>Invoice folder, relative to the content root.</summary>
    public string Directory { get; set; } = "invoices";
}
