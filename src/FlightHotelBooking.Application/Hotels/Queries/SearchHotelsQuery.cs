using AutoMapper;
using FlightHotelBooking.Application.Common.Caching;
using FlightHotelBooking.Domain.Repositories;
using MediatR;

namespace FlightHotelBooking.Application.Hotels.Queries;

public sealed record SearchHotelsQuery(string? City, DateOnly? CheckIn, DateOnly? CheckOut) : IRequest<IReadOnlyList<HotelDto>>;

public sealed record HotelDto(Guid Id, string Name, string City, string Country, decimal NightlyRate, int AvailableRooms);

public sealed class SearchHotelsQueryHandler(IHotelRepository hotelRepository, ICacheService cacheService, IMapper mapper)
    : IRequestHandler<SearchHotelsQuery, IReadOnlyList<HotelDto>>
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    public async Task<IReadOnlyList<HotelDto>> Handle(SearchHotelsQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = CreateCacheKey(request);

        return await cacheService.GetOrCreateAsync(
            cacheKey,
            async token =>
            {
                var hotels = await hotelRepository.SearchAsync(request.City, request.CheckIn, request.CheckOut, token);
                return mapper.Map<IReadOnlyList<HotelDto>>(hotels);
            },
            CacheDuration,
            cancellationToken);
    }

    private static string CreateCacheKey(SearchHotelsQuery request)
        => string.Join(
            ':',
            "hotels",
            Normalize(request.City),
            request.CheckIn?.ToString("yyyyMMdd") ?? "any",
            request.CheckOut?.ToString("yyyyMMdd") ?? "any");

    private static string Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? "any" : value.Trim().ToUpperInvariant();
}
