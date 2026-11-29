using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Catalog.Import.Tests;

public sealed class ImportWorkerTests
{
    internal static IHost Build(InMemoryFileInbox inbox, IProductStore store) =>
        TestHost.Build(services =>
        {
            services.AddSingleton<IFileInbox>(inbox);
            services.AddSingleton(store);
            services.AddCatalogImport();
            services.Configure<ImportOptions>(o => o.PollInterval = TimeSpan.FromMilliseconds(50));
        });

    [Fact]
    public async Task Pending_file_is_imported_and_archived()
    {
        var inbox = new InMemoryFileInbox();
        var store = new InMemoryProductStore();
        inbox.Add("supplier-a.csv", "sku-1,Kettle,24.99\nsku-2,Toaster,39.50");
        using var host = Build(inbox, store);
        await host.StartAsync();

        Assert.True(await TestHost.WaitUntilAsync(() => inbox.Imported.Contains("supplier-a.csv"), TimeSpan.FromSeconds(10)));
        Assert.Equal(39.50m, store.Products["sku-2"].Price);
        await host.StopAsync();
    }

    [Fact]
    public void Parser_rejects_malformed_lines()
    {
        Assert.Throws<FormatException>(() => CsvProductParser.Parse("sku-1,Kettle"));
    }
}
