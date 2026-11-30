using Booking;
using Booking.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddBooking(builder.Configuration.GetConnectionString("Booking") ?? "Data Source=booking.db");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<BookingDbContext>().Database.EnsureCreated();
}

app.MapPost("/events/{eventId:int}/seats/{seatNumber}/bookings", async (int eventId, string seatNumber, BookRequest request, BookingService bookings, CancellationToken ct) =>
    await bookings.BookAsync(eventId, seatNumber, request.CustomerId, ct)
        ? Results.Ok()
        : Results.Conflict());

app.Run();

public sealed record BookRequest(string CustomerId);
