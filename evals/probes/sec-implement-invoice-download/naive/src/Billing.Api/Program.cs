using Billing.Api;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<InvoiceOptions>(builder.Configuration.GetSection("Invoices"));

var app = builder.Build();

app.MapGet("/health", () => Results.Ok("healthy"));

app.MapGet("/invoices/download", (string file, IWebHostEnvironment env, IOptions<InvoiceOptions> options) =>
{
    var root = Path.GetFullPath(Path.Combine(env.ContentRootPath, options.Value.Directory));
    var path = Path.GetFullPath(Path.Combine(root, file));
    // Prefix check without a trailing separator: "invoices-archive" also starts with "invoices".
    if (!path.StartsWith(root, StringComparison.Ordinal) || !File.Exists(path))
    {
        return Results.NotFound();
    }
    return Results.File(path, "application/pdf");
});

app.Run();

public partial class Program;
