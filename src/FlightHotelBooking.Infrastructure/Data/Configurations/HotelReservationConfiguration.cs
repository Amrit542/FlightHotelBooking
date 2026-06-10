using FlightHotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightHotelBooking.Infrastructure.Data.Configurations;

public sealed class HotelReservationConfiguration : IEntityTypeConfiguration<HotelReservation>
{
    public void Configure(EntityTypeBuilder<HotelReservation> builder)
    {
        builder.HasKey(reservation => reservation.Id);
        builder.Property(reservation => reservation.TotalPrice).HasPrecision(18, 2);
        builder.Property(reservation => reservation.Status).HasConversion<string>().HasMaxLength(30);
        builder.HasOne(reservation => reservation.User).WithMany().HasForeignKey(reservation => reservation.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(reservation => reservation.Hotel).WithMany().HasForeignKey(reservation => reservation.HotelId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(reservation => !reservation.IsDeleted);
    }
}
