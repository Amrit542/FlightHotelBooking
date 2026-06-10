using FlightHotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightHotelBooking.Infrastructure.Data.Configurations;

public sealed class FlightBookingConfiguration : IEntityTypeConfiguration<FlightBooking>
{
    public void Configure(EntityTypeBuilder<FlightBooking> builder)
    {
        builder.HasKey(booking => booking.Id);
        builder.Property(booking => booking.TotalPrice).HasPrecision(18, 2);
        builder.Property(booking => booking.Status).HasConversion<string>().HasMaxLength(30);
        builder.HasOne(booking => booking.User).WithMany().HasForeignKey(booking => booking.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(booking => booking.Flight).WithMany().HasForeignKey(booking => booking.FlightId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(booking => !booking.IsDeleted);
    }
}
