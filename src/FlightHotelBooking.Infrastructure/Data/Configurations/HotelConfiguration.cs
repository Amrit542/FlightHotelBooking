using FlightHotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightHotelBooking.Infrastructure.Data.Configurations;

public sealed class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.HasKey(hotel => hotel.Id);
        builder.Property(hotel => hotel.Name).HasMaxLength(160).IsRequired();
        builder.Property(hotel => hotel.City).HasMaxLength(80).IsRequired();
        builder.Property(hotel => hotel.Country).HasMaxLength(80).IsRequired();
        builder.Property(hotel => hotel.NightlyRate).HasPrecision(18, 2);
        builder.HasIndex(hotel => hotel.City);
        builder.HasQueryFilter(hotel => !hotel.IsDeleted);
    }
}
