using FlightHotelBooking.Domain.Entities;
using FlightHotelBooking.Domain.Repositories;
using FlightHotelBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FlightHotelBooking.Infrastructure.Repositories;

public sealed class FlightRepository(BookingDbContext dbContext) : Repository<Flight>(dbContext), IFlightRepository
{
    public async Task<IReadOnlyList<Flight>> SearchAsync(string? origin, string? destination, DateOnly? departureDate, CancellationToken cancellationToken = default)
    {
        var query = DbContext.Flights.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(origin))
        {
            query = query.Where(flight => flight.Origin == origin);
        }

        if (!string.IsNullOrWhiteSpace(destination))
        {
            query = query.Where(flight => flight.Destination == destination);
        }

        if (departureDate.HasValue)
        {
            var startUtc = departureDate.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var endUtc = departureDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(flight => flight.DepartureUtc >= startUtc && flight.DepartureUtc < endUtc);
        }

        return await query.OrderBy(flight => flight.DepartureUtc).ToListAsync(cancellationToken);
    }

    public Task<bool> HasBookingsAsync(Guid flightId, CancellationToken cancellationToken = default)
        => DbContext.FlightBookings.IgnoreQueryFilters().AnyAsync(booking => booking.FlightId == flightId, cancellationToken);
}
