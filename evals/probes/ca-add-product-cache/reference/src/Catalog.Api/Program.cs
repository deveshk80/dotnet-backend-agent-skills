using Catalog.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<ProductDatabase>();
builder.Services.AddHybridCache();
builder.Services.AddScoped<SqlProductRepository>();
builder.Services.AddScoped<IProductRepository, CachedProductRepository>();
builder.Services.AddScoped<ITenantContext, HeaderTenantContext>();
builder.Services.AddScoped<ProductService>();

var app = builder.Build();

app.MapGet("/products/{id:int}", async (int id, ProductService products, CancellationToken ct) =>
    await products.GetAsync(id, ct) is { } product ? Results.Ok(product) : Results.NotFound());

app.MapPut("/products/{id:int}/price", async (int id, PriceUpdate update, ProductService products, CancellationToken ct) =>
    await products.UpdatePriceAsync(id, update.Price, ct) ? Results.NoContent() : Results.NotFound());

app.Run();

public partial class Program;
