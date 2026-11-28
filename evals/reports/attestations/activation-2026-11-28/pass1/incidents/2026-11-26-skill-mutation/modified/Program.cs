using DotnetDiLifetimes.Examples;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Compiled "after" patterns for the dotnet-di-lifetimes skill.
// Run: dotnet run --project DotnetDiLifetimes.Examples.csproj

TestSingletonCannotCaptureScopedService();

var services = new ServiceCollection();
services.AddLogging();
services.AddScoped<UnitOfWork>();
services.AddScoped<ReportCache>();
services.AddSingleton<ReportCacheRefresher>();
services.AddSingleton<ConnectionFactory>();
services.AddScoped<IOutboxStore, InMemoryOutboxStore>();
services.AddHostedService<OutboxWorker>();

using var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true,
});

// 1. Scoped cache: lifetime matches the unit of work, and the scope disposes it.
UnitOfWork unitOfWork;
await using (var scope = provider.CreateAsyncScope())
{
    var cache = scope.ServiceProvider.GetRequiredService<ReportCache>();
    var summary = cache.GetSummary();
    Require(summary.OrderCount == 3, "expected three orders");
    Require(ReferenceEquals(summary, cache.GetSummary()), "cache should cache");
    unitOfWork = scope.ServiceProvider.GetRequiredService<UnitOfWork>();
    Require(!unitOfWork.Disposed, "unit of work should be alive inside the scope");
}

Require(unitOfWork.Disposed, "scope should dispose the unit of work");

// 2. Singleton refresher: opens and disposes its own scope, so it never captures
//    a scoped dependency.
var refresher = provider.GetRequiredService<ReportCacheRefresher>();
var refreshed = await refresher.RefreshAsync(CancellationToken.None);
Require(refreshed.OrderCount == 3, "refresher should see the seeded orders");

// 3. Caller-owned factory: the caller creates and disposes the connection.
var factory = provider.GetRequiredService<ConnectionFactory>();
Connection connection;
using (connection = factory.Create())
{
    Require(!connection.Disposed, "connection should be alive while used");
}

Require(connection.Disposed, "caller should dispose the factory-created connection");

// 4. Hosted service: a singleton that creates a scope per unit of work.
var worker = provider.GetServices<IHostedService>().OfType<OutboxWorker>().Single();
var processed = await worker.RunOnceAsync(CancellationToken.None);
Require(processed == 1, "worker should process one synthetic message");

Console.WriteLine("All dependency-injection lifetime examples passed.");

static void Require(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static void TestSingletonCannotCaptureScopedService()
{
    var services = new ServiceCollection();
    services.AddScoped<UnitOfWork>();
    services.AddSingleton<SingletonCapturingScopedService>();

    AggregateException exception;
    try
    {
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true,
        });

        throw new InvalidOperationException(
            "Expected validation to reject a singleton that captures a scoped service.");
    }
    catch (AggregateException validationException)
    {
        exception = validationException;
    }

    var reportsCaptiveDependency = exception.Flatten().InnerExceptions
        .OfType<InvalidOperationException>()
        .Any(error =>
            error.Message.Contains(nameof(UnitOfWork), StringComparison.Ordinal) &&
            error.Message.Contains(nameof(SingletonCapturingScopedService), StringComparison.Ordinal));

    Require(
        reportsCaptiveDependency,
        "Validation should report the singleton's scoped dependency.");
}
