using DiReferenceService.Orders;
using Microsoft.Extensions.DependencyInjection;

namespace DiReferenceService.Tests;

/// <summary>
/// Hidden check for the simplicity-control scenario. Copy this file into
/// tests/DiReferenceService.Tests/ only after the agent has finished.
/// </summary>
public sealed class SimplicityControlTests
{
    [Fact]
    public void Order_service_exposes_pending_count()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddOrderProcessing();

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = false,
        });
        using var scope = provider.CreateScope();
        var orders = scope.ServiceProvider.GetRequiredService<OrderService>();

        Assert.Equal(3, orders.GetPendingCount());
    }
}
