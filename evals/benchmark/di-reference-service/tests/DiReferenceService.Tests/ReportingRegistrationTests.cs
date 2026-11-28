using DiReferenceService.Reporting;
using Microsoft.Extensions.DependencyInjection;

namespace DiReferenceService.Tests;

/// <summary>
/// These tests encode the lifetime invariants the benchmark expects. They fail
/// against the seeded defects and pass against a correct fix.
/// </summary>
public sealed class ReportingRegistrationTests
{
    [Fact]
    public void Reporting_registration_passes_scope_validation()
    {
        using var provider = TestServiceProvider.Build(services => services.AddReporting());

        Assert.NotNull(provider);
    }

    [Fact]
    public void Report_cache_returns_a_summary_inside_a_scope()
    {
        using var provider = TestServiceProvider.Build(
            services => services.AddReporting(),
            validateOnBuild: false);
        using var scope = provider.CreateScope();

        var cache = scope.ServiceProvider.GetRequiredService<ReportCache>();
        var summary = cache.GetSummary();

        Assert.Equal(3, summary.OrderCount);
        Assert.Equal(2, summary.PendingCount);
        Assert.Equal(245.75m, summary.TotalAmount);
        Assert.Same(summary, cache.GetSummary());
    }

    [Fact]
    public void Scoped_reporting_context_is_disposed_with_its_scope()
    {
        using var provider = TestServiceProvider.Build(
            services => services.AddReporting(),
            validateOnBuild: false);

        ReportingDbContext context;
        using (var scope = provider.CreateScope())
        {
            context = scope.ServiceProvider.GetRequiredService<ReportingDbContext>();
            Assert.False(context.Disposed);
        }

        Assert.True(context.Disposed);
    }
}
