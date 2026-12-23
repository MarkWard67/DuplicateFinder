using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;

namespace DuplicateFinderLib.Caching;

public abstract class Cache<TKey, TValue>(ISemaphoreCache<TKey> semaphoreCache) : ICache<TKey, TValue>
{
    private readonly ConcurrentDictionary<string, MemoryCache> _caches = new()
    {
        [string.Empty] = CreateMemoryCache()
    };

    public void Dispose()
    {
        semaphoreCache.Dispose();
        foreach (var cache in _caches.Values)
        {
            cache.Dispose();
        }
    }

    public virtual async Task<TValue> GetOrCreateAsync(
        TKey key,
        Func<TKey, Task<TValue>> objectFactoryAsync,
        CancellationToken cancellationToken)
    {
        return await GetOrCreateAsync(
            key,
            string.Empty,
            objectFactoryAsync,
            cancellationToken
        );
    }

    public virtual async Task<TValue> GetOrCreateAsync(
        TKey key,
        string region,
        Func<TKey, Task<TValue>> objectFactoryAsync,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);

        // Fast Path: If it's a cache hit, return immediately without locking
        var cache = GetOrCreateMemoryCacheForRegion(region);
        if (cache.TryGetValue(key, out TValue? cachedObject) && cachedObject != null)
        {
            return cachedObject;
        }

        // Get or create a lock specific only to this key
        var semaphore = await GetSemaphore(key, cancellationToken);
        await semaphore.WaitAsync(cancellationToken);

        try
        {
            // Double-Check: Another thread might have populated the cache 
            // while this thread was waiting for the semaphore.
            if (cache.TryGetValue(key, out cachedObject) && cachedObject != null)
            {
                return cachedObject;
            }

            cachedObject = await objectFactoryAsync(key);

            cache.Set(
                key,
                cachedObject,
                CacheEntryOptionsFactory(cancellationToken)
            );

            return cachedObject;
        }
        finally
        {
            semaphore.Release();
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

    private async Task<SemaphoreSlim> GetSemaphore(
        [DisallowNull] TKey key,
        CancellationToken cancellationToken)
    {
        var semaphore = await semaphoreCache.GetOrCreateAsync(
            key,
            _ => semaphoreCache.CreateSemaphore(),
            cancellationToken);
        return semaphore;
    }

    protected virtual MemoryCacheEntryOptions CacheEntryOptionsFactory(CancellationToken cancellationToken)
    {
        return new MemoryCacheEntryOptions()
            .AddExpirationToken(
                new CancellationChangeToken(cancellationToken));
    }
}