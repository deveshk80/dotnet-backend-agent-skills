using System.Net.Http.Json;

namespace Inventory.Client;

public sealed record StockLevel(int Available);
public sealed record ReservationRequest(string Sku, int Quantity);
public sealed record ReservationCreated(string ReservationId);

public sealed class InventoryClient(HttpClient http)
{
    public async Task<int> GetAvailableAsync(string sku, CancellationToken cancellationToken = default)
    {
        var stock = await http.GetFromJsonAsync<StockLevel>($"stock/{Uri.EscapeDataString(sku)}", cancellationToken);
        return stock!.Available;
    }

    public async Task<string> ReserveAsync(string sku, int quantity, CancellationToken cancellationToken = default)
    {
        using var response = await http.PostAsJsonAsync("reservations", new ReservationRequest(sku, quantity), cancellationToken);
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<ReservationCreated>(cancellationToken);
        return created!.ReservationId;
    }
}
