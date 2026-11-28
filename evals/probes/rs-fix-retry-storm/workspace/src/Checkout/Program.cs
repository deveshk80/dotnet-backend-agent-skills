using Checkout;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInventoryClient(new Uri(builder.Configuration["Inventory:BaseAddress"] ?? "http://localhost:5100/"));
builder.Services.AddCheckout();

var app = builder.Build();
app.MapPost("/checkout", async (Cart cart, CheckoutService checkout, CancellationToken ct) =>
    await checkout.CheckoutAsync(cart, ct) ? Results.Ok() : Results.Conflict("out of stock"));
app.Run();
