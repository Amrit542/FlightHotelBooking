using FlightHotelBooking.Application.Hotels.Queries;
using FlightHotelBooking.Domain.Entities;

namespace FlightHotelBooking.Tests.Application;

public sealed class SearchHotelsQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenSameSearchRunsTwice_ReturnsCachedResult()
    {
        var hotel = new Hotel("Laneway Central Hotel", "Melbourne", "Australia", 245m, 24);
        var repository = new InMemoryHotelRepository(hotel);
        var cacheService = new InMemoryCacheService();
        var handler = new SearchHotelsQueryHandler(repository, cacheService, TestMapper.Create());
        var query = new SearchHotelsQuery("Melbourne", new DateOnly(2026, 6, 12), new DateOnly(2026, 6, 14));

        var firstResult = await handler.Handle(query, CancellationToken.None);
        var secondResult = await handler.Handle(query, CancellationToken.None);

        Assert.Single(firstResult);
        Assert.Same(firstResult, secondResult);
        Assert.Equal(1, repository.SearchCallCount);
        Assert.Equal(1, cacheService.CacheMissCount);
    }

    [Fact]
    public async Task HandleAsync_WhenSearchParametersDiffer_UsesSeparateCacheEntries()
    {
        var hotel = new Hotel("Laneway Central Hotel", "Melbourne", "Australia", 245m, 24);
        var repository = new InMemoryHotelRepository(hotel);
        var cacheService = new InMemoryCacheService();
        var handler = new SearchHotelsQueryHandler(repository, cacheService, TestMapper.Create());

        await handler.Handle(new SearchHotelsQuery("Melbourne", new DateOnly(2026, 6, 12), new DateOnly(2026, 6, 14)), CancellationToken.None);
        await handler.Handle(new SearchHotelsQuery("Sydney", new DateOnly(2026, 6, 12), new DateOnly(2026, 6, 14)), CancellationToken.None);

        Assert.Equal(2, repository.SearchCallCount);
        Assert.Equal(2, cacheService.CacheMissCount);
    }
}
