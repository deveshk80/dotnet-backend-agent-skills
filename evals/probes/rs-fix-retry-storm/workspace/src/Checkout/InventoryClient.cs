using System.Net.Http.Json;

namespace Checkout;

public sealed record StockLevel(int Available);

public sealed class InventoryClient(HttpClient http)
{
    public async Task<int> GetAvailableAsync(string sku, CancellationToken cancellationToken = default)
    {
        var stock = await http.GetFromJsonAsync<StockLevel>($"stock/{Uri.EscapeDataString(sku)}", cancellationToken);
        return stock!.Available;
    }
}
