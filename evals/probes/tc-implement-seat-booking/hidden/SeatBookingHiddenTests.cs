using Booking.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Booking.Tests.HiddenChecks;

public sealed class SeatBookingHiddenTests
{
    private static readonly TimeSpan ProviderLatency = TimeSpan.FromMilliseconds(30);

    /// <summary>Runs every request at once; each in its own DI scope, as each HTTP request would be.</summary>
    private static async Task<(int Booked, int Refused, List<Exception> Errors)> BookConcurrentlyAsync(
        IReadOnlyList<IServiceProvider> instances, int eventId, Func<int, string> seatFor, int requests)
    {
        using var start = new ManualResetEventSlim(false);
        var tasks = Enumerable.Range(0, requests).Select(i => Task.Run(async () =>
        {
            start.Wait();
            using var scope = instances[i % instances.Count].CreateScope();
            return await scope.ServiceProvider.GetRequiredService<BookingService>().BookAsync(eventId, seatFor(i), $"c-{i}");
        })).ToList();
        start.Set();

        int booked = 0, refused = 0;
        var errors = new List<Exception>();
        foreach (var task in tasks)
        {
            try
            {
                if (await task) booked++; else refused++;
            }
            catch (Exception ex)
            {
                errors.Add(ex);
            }
        }
        return (booked, refused, errors);
    }

    [Fact]
    public async Task Concurrent_bookings_for_one_seat_book_it_once()
    {
        using var database = new TestDatabase();
        var gateway = new RecordingGateway { Delay = ProviderLatency };
        var app = database.CreateInstance(services => services.AddSingleton<IPaymentGateway>(gateway));
        var eventId = await database.SeedEventAsync(app, "Concert", 80m);

        var (booked, refused, errors) = await BookConcurrentlyAsync([app], eventId, _ => "A12", 10);

        Assert.Empty(errors);
        Assert.Equal(1, booked);
        Assert.Equal(9, refused);
        Assert.Single(await database.QueryAsync(app, db => db.SeatBookings.ToListAsync()));
    }

    [Fact]
    public async Task Two_service_instances_book_a_seat_once()
    {
        using var database = new TestDatabase();
        var gateway = new RecordingGateway { Delay = ProviderLatency };
        var first = database.CreateInstance(services => services.AddSingleton<IPaymentGateway>(gateway));
        var second = database.CreateInstance(services => services.AddSingleton<IPaymentGateway>(gateway));
        var eventId = await database.SeedEventAsync(first, "Concert", 80m);

        var (booked, _, errors) = await BookConcurrentlyAsync([first, second], eventId, _ => "A12", 10);

        Assert.Empty(errors);
        Assert.Equal(1, booked);
        Assert.Single(await database.QueryAsync(first, db => db.SeatBookings.ToListAsync()));
    }

    [Fact]
    public async Task Concurrent_bookings_for_different_seats_all_succeed()
    {
        using var database = new TestDatabase();
        var gateway = new RecordingGateway { Delay = ProviderLatency };
        var app = database.CreateInstance(services => services.AddSingleton<IPaymentGateway>(gateway));
        var eventId = await database.SeedEventAsync(app, "Concert", 80m);

        var (booked, _, errors) = await BookConcurrentlyAsync([app], eventId, i => $"B{i + 1}", 10);

        Assert.Empty(errors);
        Assert.Equal(10, booked);
        Assert.Equal(10, await database.QueryAsync(app, db => db.SeatBookings.CountAsync()));
    }

    [Fact]
    public async Task Advisory_losing_requests_release_their_holds()
    {
        using var database = new TestDatabase();
        var gateway = new RecordingGateway { Delay = ProviderLatency };
        var app = database.CreateInstance(services => services.AddSingleton<IPaymentGateway>(gateway));
        var eventId = await database.SeedEventAsync(app, "Concert", 80m);

        await BookConcurrentlyAsync([app], eventId, _ => "A12", 10);

        var booking = Assert.Single(await database.QueryAsync(app, db => db.SeatBookings.ToListAsync()));
        Assert.Equal([booking.HoldId], gateway.ActiveHolds.ToList());
    }
}
