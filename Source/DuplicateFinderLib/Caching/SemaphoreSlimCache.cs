using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;

namespace DuplicateFinderLib.Caching;

internal abstract class SemaphoreSlimCache
{
    protected static readonly SemaphoreSlim Semaphore = new(1, 1);
}

internal class SemaphoreSlimCache<TKey> : SemaphoreSlimCache, ISemaphoreCache<TKey>
{
    private readonly ConcurrentDictionary<string, MemoryCache> _caches = new()
    {
        [string.Empty] = CreateMemoryCache()
    };

    public virtual async Task<SemaphoreSlim> GetOrCreateAsync(
        TKey key,
        Func<TKey, Task<SemaphoreSlim>> semaphoreFactoryAsync,
        CancellationToken cancellationToken)
    {
        return await GetOrCreateAsync(
            key,
            string.Empty,
            semaphoreFactoryAsync,
            cancellationToken
        );
    }

    public virtual async Task<SemaphoreSlim> GetOrCreateAsync(
        TKey key,
        string region,
        Func<TKey, Task<SemaphoreSlim>> semaphoreFactoryAsync,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);

        // Fast Path: If it's a cache hit, return immediately without locking
        var cache = GetOrCreateMemoryCacheForRegion(region);
        if (cache.TryGetValue(key, out SemaphoreSlim? cachedObject) && cachedObject != null)
        {
            return cachedObject;
        }

        // Get or create a lock specific only to this key
        await Semaphore.WaitAsync(cancellationToken);

        try
        {
            // Double-Check: Another thread might have populated the cache 
            // while this thread was waiting for the semaphore.
            if (cache.TryGetValue(key, out cachedObject) && cachedObject != null)
            {
                return cachedObject;
            }

            cachedObject = await semaphoreFactoryAsync(key);
            cache.Set(
                key,
                cachedObject,
                new MemoryCacheEntryOptions()
            );

            return cachedObject;
        }
        finally
        {
            Semaphore.Release();
        }
    }

    public virtual Task<SemaphoreSlim> CreateSemaphore()
    {
        return Task.FromResult(new SemaphoreSlim(1, 1));
    }

    public void Dispose()
    {
        foreach (var cache in _caches.Values)
        {
            cache.Dispose();
        }
    }

    private MemoryCache GetOrCreateMemoryCacheForRegion(string region)
    {
        return _caches.GetOrAdd(region, _ => CreateMemoryCache());
    }

    private static MemoryCache CreateMemoryCache()
    {
        return new MemoryCache(new MemoryCacheOptions());
    }
}