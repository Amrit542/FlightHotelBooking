using FlightHotelBooking.Domain.Entities;
using FlightHotelBooking.Domain.Repositories;
using FlightHotelBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FlightHotelBooking.Infrastructure.Repositories;

public sealed class HotelRepository(BookingDbContext dbContext) : Repository<Hotel>(dbContext), IHotelRepository
{
    public async Task<IReadOnlyList<Hotel>> SearchAsync(string? city, DateOnly? checkIn, DateOnly? checkOut, CancellationToken cancellationToken = default)
    {
        var query = DbContext.Hotels.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(hotel => hotel.City == city);
        }

        return await query.OrderBy(hotel => hotel.NightlyRate).ToListAsync(cancellationToken);
    }

    public Task<bool> HasReservationsAsync(Guid hotelId, CancellationToken cancellationToken = default)
        => DbContext.HotelReservations.IgnoreQueryFilters().AnyAsync(reservation => reservation.HotelId == hotelId, cancellationToken);
}
