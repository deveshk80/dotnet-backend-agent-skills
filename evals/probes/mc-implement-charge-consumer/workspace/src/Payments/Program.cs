using Payments;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddPayments();
builder.Build().Run();
