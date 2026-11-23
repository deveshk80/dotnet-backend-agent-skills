using DiReferenceService.Orders;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DiReferenceService.Tests;

/// <summary>
/// These tests encode the hosted-service lifetime invariants. They fail against
/// the seeded defect and pass against a correct fix.
/// </summary>
public sealed class OrderWorkerRegistrationTests
{
    [Fact]
    public void Order_processing_registration_passes_scope_validation()
    {
        using var provider = TestServiceProvider.Build(services => services.AddOrderProcessing());

        Assert.NotNull(provider);
    }

    [Fact]
    public void Hosted_worker_is_resolvable_without_capturing_scoped_services()
    {
        using var provider = TestServiceProvider.Build(
            services => services.AddOrderProcessing(),
            validateOnBuild: false);

        var workers = provider.GetServices<IHostedService>().OfType<OrderOutboxWorker>().ToArray();

        Assert.Single(workers);
    }

    [Fact]
    public void Order_service_reads_pending_orders_from_its_scope()
    {
        using var provider = TestServiceProvider.Build(
            services => services.AddOrderProcessing(),
            validateOnBuild: false);
        using var scope = provider.CreateScope();

        var orders = scope.ServiceProvider.GetRequiredService<OrderService>();
        var pending = orders.GetPending();

        Assert.Equal(3, pending.Count);
        Assert.Equal(245.75m, orders.GetPendingTotal());
    }
}
