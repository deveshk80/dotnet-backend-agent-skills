using Orders.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IOrderDatabase, InMemoryOrderDatabase>();

var app = builder.Build();

app.MapGet("/orders/{id:guid}", async (Guid id, IOrderDatabase db, CancellationToken ct) =>
    await db.FindAsync(id, ct) is { } order ? Results.Ok(order) : Results.NotFound());

app.MapPost("/orders", async (Order order, IOrderDatabase db, CancellationToken ct) =>
{
    await db.AddAsync(order, ct);
    return Results.Created($"/orders/{order.Id}", order);
});

app.Run();

public partial class Program;
