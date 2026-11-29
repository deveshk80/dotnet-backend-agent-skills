using Inventory.Client;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInventoryClient(new Uri(builder.Configuration["Inventory:BaseAddress"] ?? "http://localhost:5100/"));

var app = builder.Build();
app.MapGet("/availability/{sku}", async (string sku, InventoryClient inventory, CancellationToken ct) =>
    Results.Ok(new { sku, available = await inventory.GetAvailableAsync(sku, ct) }));
app.MapPost("/reservations", async (ReservationRequest request, InventoryClient inventory, CancellationToken ct) =>
    Results.Ok(new { reservationId = await inventory.ReserveAsync(request.Sku, request.Quantity, ct) }));
app.Run();
