using FlightHotelBooking.Application.Flights.Queries;
using FlightHotelBooking.Domain.Entities;

namespace FlightHotelBooking.Tests.Application;

public sealed class SearchFlightsQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenSameSearchRunsTwice_ReturnsCachedResult()
    {
        var flight = new Flight("Jetstar", "JQ510", "Melbourne", "Sydney", DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(5).AddHours(1), 165m, 50);
        var repository = new InMemoryFlightRepository(flight);
        var cacheService = new InMemoryCacheService();
        var handler = new SearchFlightsQueryHandler(repository, cacheService, TestMapper.Create());
        var query = new SearchFlightsQuery("Melbourne", "Sydney", new DateOnly(2026, 6, 12));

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
        var flight = new Flight("Jetstar", "JQ510", "Melbourne", "Sydney", DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(5).AddHours(1), 165m, 50);
        var repository = new InMemoryFlightRepository(flight);
        var cacheService = new InMemoryCacheService();
        var handler = new SearchFlightsQueryHandler(repository, cacheService, TestMapper.Create());

        await handler.Handle(new SearchFlightsQuery("Melbourne", "Sydney", new DateOnly(2026, 6, 12)), CancellationToken.None);
        await handler.Handle(new SearchFlightsQuery("Sydney", "Melbourne", new DateOnly(2026, 6, 12)), CancellationToken.None);

        Assert.Equal(2, repository.SearchCallCount);
        Assert.Equal(2, cacheService.CacheMissCount);
    }
}
