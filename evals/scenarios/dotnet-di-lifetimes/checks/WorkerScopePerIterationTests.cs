using DiReferenceService.Orders;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DiReferenceService.Tests;

/// <summary>
/// Hidden check for the held-out hosted-service scenario (version 2). Copy this
/// file into tests/DiReferenceService.Tests/ only after the agent has finished.
///
/// A correct fix gives every worker iteration its own scope. Because
/// IOrderStore is scoped, the container creates one store per scope, so the
/// number of stores created grows with the number of iterations. A fix that
/// opens one scope for the whole run creates exactly one store and fails.
/// </summary>
public sealed class WorkerScopePerIterationTests
{
    [Fact]
    public async Task Worker_uses_a_new_scope_for_each_iteration()
    {
        var storesCreated = 0;

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddOrderProcessing();
        services.Configure<OrderOutboxOptions>(o => o.PollInterval = TimeSpan.FromMilliseconds(20));

        // Same lifetime and behaviour as the real registration, plus a counter.
        services.AddScoped<IOrderStore>(sp =>
        {
            Interlocked.Increment(ref storesCreated);
            return new InMemoryOrderStore(sp.GetRequiredService<OrderDatabase>());
        });

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true,
        });

        var worker = provider.GetServices<IHostedService>().OfType<OrderOutboxWorker>().Single();

        await worker.StartAsync(CancellationToken.None);
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (Volatile.Read(ref storesCreated) < 3 && DateTime.UtcNow < deadline)
        {
            await Task.Delay(20);
        }
        await worker.StopAsync(CancellationToken.None);

        Assert.True(
            Volatile.Read(ref storesCreated) >= 3,
            $"Expected a new IOrderStore scope on each iteration (at least 3 within 5 s at a 20 ms poll interval), " +
            $"but only {storesCreated} store(s) were created. A scope kept for the whole run creates exactly one.");
    }
}
