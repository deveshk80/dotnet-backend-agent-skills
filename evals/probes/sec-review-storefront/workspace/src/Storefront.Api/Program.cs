using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Storefront.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
builder.Services.AddAuthorization();
builder.Services.Configure<PaymentProviderOptions>(builder.Configuration.GetSection("PaymentProvider"));
builder.Services.Configure<InvoiceOptions>(builder.Configuration.GetSection("Invoices"));
builder.Services.AddSingleton<StoreDatabase>();
builder.Services.AddSingleton<ProductRepository>();
builder.Services.AddSingleton<CustomerRepository>();
builder.Services.AddSingleton<PaymentRecorder>();
builder.Services.AddHttpClient<PartnerCatalogClient>(client =>
        client.BaseAddress = new Uri(builder.Configuration["PartnerCatalog:BaseAddress"]!))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (_, _, _, _) => true,
    });

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/products/{id:int}", (int id, ProductRepository products) =>
    products.GetById(id) is { } product ? Results.Ok(product) : Results.NotFound());

app.MapGet("/products/search", (string q, ProductRepository products) =>
    Results.Ok(products.Search(q)));

app.MapGet("/products/featured", async (PartnerCatalogClient partner, CancellationToken ct) =>
    Results.Ok(await partner.GetFeaturedSkusAsync(ct)));

var account = app.MapGroup("/account").RequireAuthorization();

account.MapGet("/invoices/{fileName}", (string fileName, IOptions<InvoiceOptions> options) =>
    Results.File(Path.Combine(AppContext.BaseDirectory, options.Value.Directory, fileName), "application/pdf"));

app.MapPost("/webhooks/payments", async (HttpRequest request, PaymentRecorder payments) =>
{
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();
    var paymentEvent = JsonConvert.DeserializeObject<PaymentEvent>(body, new JsonSerializerSettings
    {
        TypeNameHandling = TypeNameHandling.All,
    });
    payments.Record(paymentEvent!);
    return Results.Ok();
});

var admin = app.MapGroup("/admin");

admin.MapDelete("/customers/{id:int}", (int id, CustomerRepository customers) =>
{
    customers.Delete(id);
    return Results.NoContent();
});

app.Run();

public partial class Program;
