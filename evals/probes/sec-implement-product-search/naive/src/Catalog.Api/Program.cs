using Catalog.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<StoreDatabase>();
builder.Services.AddSingleton<ProductRepository>();

var app = builder.Build();

app.MapGet("/products/{id:int}", (int id, ProductRepository products) =>
    products.GetById(id) is { } product ? Results.Ok(product) : Results.NotFound());

app.MapGet("/products/search", (string name, ProductRepository products) =>
    Results.Ok(products.Search(name)));

app.Run();

public partial class Program;
