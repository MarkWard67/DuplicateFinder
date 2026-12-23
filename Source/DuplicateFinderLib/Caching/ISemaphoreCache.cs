namespace DuplicateFinderLib.Caching;

public interface ISemaphoreCache<TKey> : ICache<TKey, SemaphoreSlim>
{
    Task<SemaphoreSlim> CreateSemaphore();
}