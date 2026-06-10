using FlightHotelBooking.Domain.Entities;

namespace FlightHotelBooking.Domain.Repositories;

public interface IHotelRepository : IRepository<Hotel>
{
    Task<IReadOnlyList<Hotel>> SearchAsync(string? city, DateOnly? checkIn, DateOnly? checkOut, CancellationToken cancellationToken = default);
    Task<bool> HasReservationsAsync(Guid hotelId, CancellationToken cancellationToken = default);
}
