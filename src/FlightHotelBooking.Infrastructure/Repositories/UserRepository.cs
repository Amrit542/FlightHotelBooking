using FlightHotelBooking.Domain.Entities;
using FlightHotelBooking.Domain.Repositories;
using FlightHotelBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FlightHotelBooking.Infrastructure.Repositories;

public sealed class UserRepository(BookingDbContext dbContext) : Repository<User>(dbContext), IUserRepository
{
    public async Task<bool> HasBookingsOrReservationsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var hasFlightBookings = await DbContext.FlightBookings
            .IgnoreQueryFilters()
            .AnyAsync(booking => booking.UserId == userId, cancellationToken);

        if (hasFlightBookings)
        {
            return true;
        }

        return await DbContext.HotelReservations
            .IgnoreQueryFilters()
            .AnyAsync(reservation => reservation.UserId == userId, cancellationToken);
    }
}
