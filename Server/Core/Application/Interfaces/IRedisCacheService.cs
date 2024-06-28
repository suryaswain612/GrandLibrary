namespace Application.Interfaces
{
    public interface IRedisCacheService
    {
        /// <summary>
        /// Sets a value in the Redis cache.
        /// </summary>
        Task SetAsync<T>(string category, string identifier, T value, TimeSpan? expiry = null);

        /// <summary>
        /// Retrieves a value from the Redis cache.
        /// </summary>
        Task<T?> GetAsync<T>(string category, string identifier) where T : class, new();

        /// <summary>
        /// Removes a cache entry.
        /// </summary>
        Task RemoveAsync(string category, string identifier);

        /// <summary>
        /// Removes cache entries by prefix.
        /// </summary>
        Task RemoveByPrefixAsync(string prefix);
    }
}
