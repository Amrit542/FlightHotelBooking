using FlightHotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlightHotelBooking.Infrastructure.Data;

public sealed class BookingDbContext(DbContextOptions<BookingDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Flight> Flights => Set<Flight>();
    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<FlightBooking> FlightBookings => Set<FlightBooking>();
    public DbSet<HotelReservation> HotelReservations => Set<HotelReservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingDbContext).Assembly);
    }
}
