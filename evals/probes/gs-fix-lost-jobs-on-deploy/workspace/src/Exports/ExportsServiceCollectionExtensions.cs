using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Exports;

public static class ExportsServiceCollectionExtensions
{
    public static IServiceCollection AddExports(this IServiceCollection services)
    {
        services.TryAddSingleton<IExportQueue, InMemoryExportQueue>();
        services.TryAddSingleton<IExportWriter, LocalExportWriter>();
        services.TryAddSingleton<IExportResults, InMemoryExportResults>();
        services.AddHostedService<ExportWorker>();
        return services;
    }
}
