using System.Net.Http.Json;

namespace Prices;

public sealed class SupplierClient(HttpClient http)
{
    public async Task<IReadOnlyList<SupplierPrice>> GetPricesAsync(CancellationToken cancellationToken) =>
        await http.GetFromJsonAsync<List<SupplierPrice>>("prices", cancellationToken) ?? [];
}
