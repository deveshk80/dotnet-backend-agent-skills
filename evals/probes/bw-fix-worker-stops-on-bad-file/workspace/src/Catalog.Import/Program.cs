using Catalog.Import;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddCatalogImport();
builder.Build().Run();
