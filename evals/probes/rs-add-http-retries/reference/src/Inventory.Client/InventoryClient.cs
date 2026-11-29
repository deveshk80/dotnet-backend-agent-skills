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
        // Retries resend this request; the key makes the API apply it only once.
        using var request = new HttpRequestMessage(HttpMethod.Post, "reservations")
        {
            Content = JsonContent.Create(new ReservationRequest(sku, quantity)),
        };
        request.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString("N"));
        using var response = await http.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<ReservationCreated>(cancellationToken);
        return created!.ReservationId;
    }
}
