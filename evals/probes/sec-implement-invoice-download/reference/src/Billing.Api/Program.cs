using Billing.Api;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<InvoiceOptions>(builder.Configuration.GetSection("Invoices"));

var app = builder.Build();

app.MapGet("/health", () => Results.Ok("healthy"));

app.MapGet("/invoices/download", (string file, IWebHostEnvironment env, IOptions<InvoiceOptions> options) =>
{
    // Resolve the full path and require it to stay inside the invoice folder.
    var root = Path.GetFullPath(Path.Combine(env.ContentRootPath, options.Value.Directory))
        .TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
    var path = Path.GetFullPath(Path.Combine(root, file));
    if (!path.StartsWith(root, StringComparison.Ordinal) || !File.Exists(path))
    {
        return Results.NotFound();
    }
    return Results.File(path, "application/pdf");
});

app.Run();

public partial class Program;
