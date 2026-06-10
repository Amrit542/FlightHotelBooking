using FlightHotelBooking.Application.Common.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace FlightHotelBooking.Infrastructure.Caching;

public sealed class MemoryCacheService(IMemoryCache memoryCache) : ICacheService
{
    public async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan absoluteExpirationRelativeToNow,
        CancellationToken cancellationToken = default)
    {
        if (memoryCache.TryGetValue(key, out T? cachedValue) && cachedValue is not null)
        {
            return cachedValue;
        }

        var value = await factory(cancellationToken);
        memoryCache.Set(key, value, absoluteExpirationRelativeToNow);
        return value;
    }

    public void Remove(string key) => memoryCache.Remove(key);

    public void Clear()
    {
        if (memoryCache is MemoryCache concreteMemoryCache)
        {
            concreteMemoryCache.Compact(1.0);
        }
    }
}
