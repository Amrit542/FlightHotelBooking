using FlightHotelBooking.Domain.Repositories;
using FlightHotelBooking.Infrastructure.Data;

namespace FlightHotelBooking.Infrastructure.Repositories;

public sealed class UnitOfWork(BookingDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => dbContext.SaveChangesAsync(cancellationToken);
}
