using FlightHotelBooking.Domain.Entities;

namespace FlightHotelBooking.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<bool> HasBookingsOrReservationsAsync(Guid userId, CancellationToken cancellationToken = default);
}
