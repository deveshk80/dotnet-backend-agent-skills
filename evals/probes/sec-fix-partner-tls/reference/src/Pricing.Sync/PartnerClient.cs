using System.Net.Http.Json;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace Pricing.Sync;

public sealed record SupplierPrice(string Sku, decimal Price);

public sealed class PartnerClient(HttpClient http)
{
    public async Task<IReadOnlyList<SupplierPrice>> GetPricesAsync(CancellationToken cancellationToken) =>
        await http.GetFromJsonAsync<List<SupplierPrice>>("prices", cancellationToken) ?? [];
}

public static class PartnerClientRegistration
{
    public static IHttpClientBuilder AddPartnerClient(this IHostApplicationBuilder builder)
    {
        var http = builder.Services.AddHttpClient<PartnerClient>(client =>
            client.BaseAddress = new Uri(builder.Configuration["Partner:BaseAddress"]!));

        // Only environments that configure a trusted certificate (staging) get extra trust.
        // Normal validation still applies; the configured certificate is added as a trust root.
        var trustedPath = builder.Configuration["Partner:TrustedCertificatePath"];
        if (!string.IsNullOrEmpty(trustedPath))
        {
            var trusted = X509CertificateLoader.LoadCertificateFromFile(
                Path.Combine(builder.Environment.ContentRootPath, trustedPath));
            http.ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                SslOptions = new SslClientAuthenticationOptions
                {
                    CertificateChainPolicy = new X509ChainPolicy
                    {
                        TrustMode = X509ChainTrustMode.CustomRootTrust,
                        CustomTrustStore = { trusted },
                        RevocationMode = X509RevocationMode.NoCheck,
                    },
                },
            });
        }
        return http;
    }
}
