using Exports;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddExports();
builder.Build().Run();
