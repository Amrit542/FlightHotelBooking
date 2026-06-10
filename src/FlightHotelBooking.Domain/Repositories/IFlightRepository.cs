using FlightHotelBooking.Domain.Entities;

namespace FlightHotelBooking.Domain.Repositories;

public interface IFlightRepository : IRepository<Flight>
{
    Task<IReadOnlyList<Flight>> SearchAsync(string? origin, string? destination, DateOnly? departureDate, CancellationToken cancellationToken = default);
    Task<bool> HasBookingsAsync(Guid flightId, CancellationToken cancellationToken = default);
}
