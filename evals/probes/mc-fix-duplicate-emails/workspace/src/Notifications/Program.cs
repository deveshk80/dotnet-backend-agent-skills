using Notifications;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddNotifications();
builder.Build().Run();
