using AutoMapper;
using FlightHotelBooking.Application.Common.Caching;
using FlightHotelBooking.Application.Mapping;
using FlightHotelBooking.Domain.Common;
using FlightHotelBooking.Domain.Entities;
using FlightHotelBooking.Domain.Repositories;

namespace FlightHotelBooking.Tests.Application;

internal static class TestMapper
{
    public static IMapper Create()
    {
        var configuration = new MapperConfiguration(expression => expression.AddProfile<BookingProfile>());
        return configuration.CreateMapper();
    }
}

internal class InMemoryRepository<TEntity>(params TEntity[] entities) : IRepository<TEntity>
    where TEntity : BaseEntity
{
    public List<TEntity> Entities { get; } = [.. entities];

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Entities.FirstOrDefault(entity => entity.Id == id));

    public Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<TEntity>>(Entities);

    public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Entities.Add(entity);
        return Task.CompletedTask;
    }

    public void Remove(TEntity entity) => Entities.Remove(entity);
}

internal sealed class InMemoryFlightRepository(params Flight[] flights) : InMemoryRepository<Flight>(flights), IFlightRepository
{
    public bool HasBookings { get; set; }
    public int SearchCallCount { get; private set; }

    public Task<IReadOnlyList<Flight>> SearchAsync(string? origin, string? destination, DateOnly? departureDate, CancellationToken cancellationToken = default)
    {
        SearchCallCount++;
        return Task.FromResult<IReadOnlyList<Flight>>(Entities);
    }

    public Task<bool> HasBookingsAsync(Guid flightId, CancellationToken cancellationToken = default)
        => Task.FromResult(HasBookings);
}

internal sealed class InMemoryHotelRepository(params Hotel[] hotels) : InMemoryRepository<Hotel>(hotels), IHotelRepository
{
    public bool HasReservations { get; set; }
    public int SearchCallCount { get; private set; }

    public Task<IReadOnlyList<Hotel>> SearchAsync(string? city, DateOnly? checkIn, DateOnly? checkOut, CancellationToken cancellationToken = default)
    {
        SearchCallCount++;
        return Task.FromResult<IReadOnlyList<Hotel>>(Entities);
    }

    public Task<bool> HasReservationsAsync(Guid hotelId, CancellationToken cancellationToken = default)
        => Task.FromResult(HasReservations);
}

internal sealed class InMemoryUserRepository(params User[] users) : InMemoryRepository<User>(users), IUserRepository
{
    public bool HasBookingsOrReservations { get; set; }

    public Task<bool> HasBookingsOrReservationsAsync(Guid userId, CancellationToken cancellationToken = default)
        => Task.FromResult(HasBookingsOrReservations);
}

internal sealed class InMemoryUnitOfWork : IUnitOfWork
{
    public int SaveChangesCallCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveChangesCallCount++;
        return Task.FromResult(1);
    }
}

internal sealed class InMemoryCacheService : ICacheService
{
    private readonly Dictionary<string, object> cachedValues = [];

    public int CacheMissCount { get; private set; }

    public async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan absoluteExpirationRelativeToNow,
        CancellationToken cancellationToken = default)
    {
        if (cachedValues.TryGetValue(key, out var cachedValue) && cachedValue is T typedValue)
        {
            return typedValue;
        }

        CacheMissCount++;
        var value = await factory(cancellationToken);
        cachedValues[key] = value!;
        return value;
    }

    public void Remove(string key) => cachedValues.Remove(key);

    public void Clear() => cachedValues.Clear();
}
