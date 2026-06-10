using FlightHotelBooking.Domain.Common;
using FlightHotelBooking.Domain.Repositories;
using FlightHotelBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FlightHotelBooking.Infrastructure.Repositories;

public class Repository<TEntity>(BookingDbContext dbContext) : IRepository<TEntity>
    where TEntity : BaseEntity
{
    protected BookingDbContext DbContext { get; } = dbContext;

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => DbContext.Set<TEntity>().FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default)
        => await DbContext.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken);

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        => await DbContext.Set<TEntity>().AddAsync(entity, cancellationToken);

    public void Remove(TEntity entity)
        => DbContext.Set<TEntity>().Remove(entity);
}
