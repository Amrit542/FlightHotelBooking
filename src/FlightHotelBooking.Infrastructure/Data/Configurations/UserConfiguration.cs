using FlightHotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightHotelBooking.Infrastructure.Data.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(user => user.Id);
        builder.Property(user => user.FullName).HasMaxLength(120).IsRequired();
        builder.Property(user => user.Email).HasMaxLength(200).IsRequired();
        builder.HasIndex(user => user.Email).IsUnique();
        builder.HasQueryFilter(user => !user.IsDeleted);
    }
}
