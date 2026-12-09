using Prices;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddPrices(builder.Configuration);
builder.Build().Run();
