using Microsoft.Extensions.DependencyInjection;

namespace DiReferenceService.Tests;

internal static class TestServiceProvider
{
    public static ServiceProvider Build(
        Action<IServiceCollection> configure,
        bool validateOnBuild = true)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        configure(services);

        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = validateOnBuild,
        });
    }
}
