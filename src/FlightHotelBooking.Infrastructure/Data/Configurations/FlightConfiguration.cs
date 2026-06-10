using FlightHotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightHotelBooking.Infrastructure.Data.Configurations;

public sealed class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        builder.HasKey(flight => flight.Id);
        builder.Property(flight => flight.Airline).HasMaxLength(100).IsRequired();
        builder.Property(flight => flight.FlightNumber).HasMaxLength(20).IsRequired();
        builder.Property(flight => flight.Origin).HasMaxLength(80).IsRequired();
        builder.Property(flight => flight.Destination).HasMaxLength(80).IsRequired();
        builder.Property(flight => flight.Price).HasPrecision(18, 2);
        builder.HasIndex(flight => flight.FlightNumber).IsUnique();
        builder.HasIndex(flight => new { flight.Origin, flight.Destination, flight.DepartureUtc });
        builder.HasQueryFilter(flight => !flight.IsDeleted);
    }
}
