using AutoMapper;
using FlightHotelBooking.Application.Common.Caching;
using FlightHotelBooking.Domain.Repositories;
using MediatR;

namespace FlightHotelBooking.Application.Flights.Queries;

public sealed record SearchFlightsQuery(string? Origin, string? Destination, DateOnly? DepartureDate) : IRequest<IReadOnlyList<FlightDto>>;

public sealed record FlightDto(Guid Id, string Airline, string FlightNumber, string Origin, string Destination, DateTime DepartureUtc, DateTime ArrivalUtc, decimal Price, int AvailableSeats);

public sealed class SearchFlightsQueryHandler(IFlightRepository flightRepository, ICacheService cacheService, IMapper mapper)
    : IRequestHandler<SearchFlightsQuery, IReadOnlyList<FlightDto>>
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    public async Task<IReadOnlyList<FlightDto>> Handle(SearchFlightsQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = CreateCacheKey(request);

        return await cacheService.GetOrCreateAsync(
            cacheKey,
            async token =>
            {
                var flights = await flightRepository.SearchAsync(request.Origin, request.Destination, request.DepartureDate, token);
                return mapper.Map<IReadOnlyList<FlightDto>>(flights);
            },
            CacheDuration,
            cancellationToken);
    }

    private static string CreateCacheKey(SearchFlightsQuery request)
        => string.Join(
            ':',
            "flights",
            Normalize(request.Origin),
            Normalize(request.Destination),
            request.DepartureDate?.ToString("yyyyMMdd") ?? "any");

    private static string Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? "any" : value.Trim().ToUpperInvariant();
}
