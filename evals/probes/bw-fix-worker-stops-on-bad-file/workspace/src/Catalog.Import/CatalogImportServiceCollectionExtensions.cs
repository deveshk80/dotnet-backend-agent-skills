using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Catalog.Import;

public static class CatalogImportServiceCollectionExtensions
{
    public static IServiceCollection AddCatalogImport(this IServiceCollection services)
    {
        services.TryAddSingleton<IFileInbox, InMemoryFileInbox>();
        services.TryAddSingleton<IProductStore, InMemoryProductStore>();
        services.AddOptions<ImportOptions>();
        services.AddHostedService<ImportWorker>();
        return services;
    }
}
