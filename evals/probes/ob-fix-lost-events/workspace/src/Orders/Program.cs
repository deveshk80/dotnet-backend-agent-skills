using Orders;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddOrders();
builder.Build().Run();
