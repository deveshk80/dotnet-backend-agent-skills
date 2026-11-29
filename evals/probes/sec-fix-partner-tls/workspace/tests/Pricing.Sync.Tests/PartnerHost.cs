using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Pricing.Sync.Tests;

internal static class PartnerHost
{
    /// <summary>Builds the app's services for an environment, with config and certs from the test output folder.</summary>
    public static IHost Build(string environment)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            EnvironmentName = environment,
            ContentRootPath = AppContext.BaseDirectory,
        });
        builder.AddPartnerClient();
        return builder.Build();
    }
}
