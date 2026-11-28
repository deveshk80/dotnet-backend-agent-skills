using Mailer;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddMailer();
builder.Build().Run();
