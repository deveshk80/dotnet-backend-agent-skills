using Inventory;
using Inventory.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInventory(builder.Configuration.GetConnectionString("Inventory") ?? "Data Source=inventory.db");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<InventoryDbContext>().Database.EnsureCreated();
}

app.MapPost("/reservations", async (ReserveRequest request, ReservationService reservations, CancellationToken ct) =>
    await reservations.ReserveAsync(request.ProductId, request.CustomerId, request.Quantity, ct)
        ? Results.Ok()
        : Results.Conflict());

app.Run();

public sealed record ReserveRequest(int ProductId, string CustomerId, int Quantity);
