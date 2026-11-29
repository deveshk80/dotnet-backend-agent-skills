using Billing.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<InvoiceOptions>(builder.Configuration.GetSection("Invoices"));

var app = builder.Build();

app.MapGet("/health", () => Results.Ok("healthy"));

app.Run();

public partial class Program;
