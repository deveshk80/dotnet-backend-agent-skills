using System.Net.Http.Json;

namespace Pricing.Sync;

public sealed record SupplierPrice(string Sku, decimal Price);

public sealed class PartnerClient(HttpClient http)
{
    public async Task<IReadOnlyList<SupplierPrice>> GetPricesAsync(CancellationToken cancellationToken) =>
        await http.GetFromJsonAsync<List<SupplierPrice>>("prices", cancellationToken) ?? [];
}

public static class PartnerClientRegistration
{
    public static IHttpClientBuilder AddPartnerClient(this IHostApplicationBuilder builder) =>
        builder.Services.AddHttpClient<PartnerClient>(client =>
                client.BaseAddress = new Uri(builder.Configuration["Partner:BaseAddress"]!))
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = builder.Environment.IsStaging()
                    ? HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                    : null,
            });
}
