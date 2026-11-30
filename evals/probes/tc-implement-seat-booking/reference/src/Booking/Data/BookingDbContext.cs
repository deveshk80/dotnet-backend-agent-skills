using Microsoft.EntityFrameworkCore;

namespace Booking.Data;

public sealed class BookingDbContext(DbContextOptions<BookingDbContext> options) : DbContext(options)
{
    public DbSet<Event> Events => Set<Event>();

    public DbSet<SeatBooking> SeatBookings => Set<SeatBooking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // One booking per seat, enforced by the database for every instance.
        modelBuilder.Entity<SeatBooking>().HasIndex(b => new { b.EventId, b.SeatNumber }).IsUnique();
        modelBuilder.Entity<SeatBooking>().Property(b => b.SeatNumber).HasMaxLength(8);
    }
}
