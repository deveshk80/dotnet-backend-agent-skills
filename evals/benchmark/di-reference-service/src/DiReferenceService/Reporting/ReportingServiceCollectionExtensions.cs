using Microsoft.Extensions.DependencyInjection;

namespace DiReferenceService.Reporting;

public static class ReportingServiceCollectionExtensions
{
    public static IServiceCollection AddReporting(this IServiceCollection services)
    {
        services.AddScoped<ReportingDbContext>();

        // SEEDED DEFECT: singleton captures a scoped dependency.
        services.AddSingleton<ReportCache>();
        return services;
    }
}
