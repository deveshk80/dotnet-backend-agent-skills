using Booking.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Booking;

public static class BookingServiceCollectionExtensions
{
    public static IServiceCollection AddBooking(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<BookingDbContext>(options => options.UseSqlite(connectionString));
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<IPaymentGateway, FakePaymentGateway>();
        services.AddScoped<BookingService>();
        return services;
    }
}
