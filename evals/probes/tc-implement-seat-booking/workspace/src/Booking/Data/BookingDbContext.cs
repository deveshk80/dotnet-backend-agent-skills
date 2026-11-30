using Microsoft.EntityFrameworkCore;

namespace Booking.Data;

public sealed class BookingDbContext(DbContextOptions<BookingDbContext> options) : DbContext(options)
{
    public DbSet<Event> Events => Set<Event>();

    public DbSet<SeatBooking> SeatBookings => Set<SeatBooking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SeatBooking>().HasIndex(b => b.EventId);
        modelBuilder.Entity<SeatBooking>().Property(b => b.SeatNumber).HasMaxLength(8);
    }
}
