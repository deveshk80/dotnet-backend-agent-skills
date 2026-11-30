using Booking.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Booking.Tests;

public sealed class BookingServiceTests
{
    private static async Task<bool> BookAsync(IServiceProvider instance, int eventId, string seat, string customer)
    {
        using var scope = instance.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<BookingService>().BookAsync(eventId, seat, customer);
    }

    [Fact]
    public async Task Booking_a_free_seat_holds_payment_and_records_the_booking()
    {
        using var database = new TestDatabase();
        var gateway = new RecordingGateway();
        var app = database.CreateInstance(services => services.AddSingleton<IPaymentGateway>(gateway));
        var eventId = await database.SeedEventAsync(app, "Concert", 80m);

        Assert.True(await BookAsync(app, eventId, "A12", "c-1"));

        var booking = Assert.Single(await database.QueryAsync(app, db => db.SeatBookings.ToListAsync()));
        Assert.Equal("A12", booking.SeatNumber);
        Assert.Equal("c-1", booking.CustomerId);
        var hold = Assert.Single(gateway.ActiveHolds);
        Assert.Equal(hold, booking.HoldId);
        Assert.Equal(("c-1", 80m), gateway.Holds[hold]);
    }

    [Fact]
    public async Task Booking_a_taken_seat_returns_false()
    {
        using var database = new TestDatabase();
        var gateway = new RecordingGateway();
        var app = database.CreateInstance(services => services.AddSingleton<IPaymentGateway>(gateway));
        var eventId = await database.SeedEventAsync(app, "Concert", 80m);

        Assert.True(await BookAsync(app, eventId, "A12", "c-1"));
        Assert.False(await BookAsync(app, eventId, "A12", "c-2"));

        Assert.Single(await database.QueryAsync(app, db => db.SeatBookings.ToListAsync()));
    }

    [Fact]
    public async Task Booking_for_an_unknown_event_returns_false()
    {
        using var database = new TestDatabase();
        var app = database.CreateInstance();
        await database.SeedEventAsync(app, "Concert", 80m);

        Assert.False(await BookAsync(app, 999, "A12", "c-1"));
    }
}
