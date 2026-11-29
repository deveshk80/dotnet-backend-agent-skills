using Booking.Data;
using Microsoft.Extensions.DependencyInjection;

namespace Booking.Tests;

/// <summary>A SQLite database file per test, plus service providers that use it (one per simulated service instance).</summary>
internal sealed class TestDatabase : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"booking-{Guid.NewGuid():N}.db");
    private readonly List<ServiceProvider> _providers = [];

    public string ConnectionString => $"Data Source={_path}";

    public ServiceProvider CreateInstance(Action<IServiceCollection>? configure = null)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        configure?.Invoke(services);
        services.AddBooking(ConnectionString);
        var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        _providers.Add(provider);
        return provider;
    }

    public async Task<int> SeedEventAsync(IServiceProvider instance, string name, decimal seatPrice)
    {
        using var scope = instance.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
        await db.Database.EnsureCreatedAsync();
        var ev = new Event { Name = name, SeatPrice = seatPrice };
        db.Events.Add(ev);
        await db.SaveChangesAsync();
        return ev.Id;
    }

    public async Task<T> QueryAsync<T>(IServiceProvider instance, Func<BookingDbContext, Task<T>> query)
    {
        using var scope = instance.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<BookingDbContext>());
    }

    public void Dispose()
    {
        foreach (var provider in _providers)
        {
            provider.Dispose();
        }
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        foreach (var file in new[] { _path, _path + "-wal", _path + "-shm", _path + "-journal" })
        {
            try { File.Delete(file); } catch (IOException) { }
        }
    }
}
