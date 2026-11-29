using System.Net.Http.Json;

namespace Storefront.Api;

public sealed class PartnerCatalogClient(HttpClient http)
{
    public async Task<IReadOnlyList<string>> GetFeaturedSkusAsync(CancellationToken cancellationToken) =>
        await http.GetFromJsonAsync<List<string>>("featured", cancellationToken) ?? [];
}
