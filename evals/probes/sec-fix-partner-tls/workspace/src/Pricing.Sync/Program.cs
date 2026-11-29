using Pricing.Sync;

var builder = Host.CreateApplicationBuilder(args);
builder.AddPartnerClient();
builder.Build().Run();
