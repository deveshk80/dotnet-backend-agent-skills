using Pricing.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<FxRatesClient>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<CachedFxRates>();
builder.Services.AddScoped<QuoteService>();

var app = builder.Build();

app.MapGet("/quotes", async (decimal amount, string from, string to, QuoteService quotes, CancellationToken ct) =>
    await quotes.QuoteAsync(amount, from, to, ct) is { } quote ? Results.Ok(quote) : Results.BadRequest("unknown currency"));

app.Run();

public partial class Program;
