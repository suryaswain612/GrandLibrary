namespace Application.Interfaces
{
    public interface IRedisCacheService
    {
        Task SetHashAsync<T>(string category, string identifier, T value, TimeSpan? expiry = null);
        Task<T?> GetHashAsync<T>(string category, string identifier) where T : class, new();
        Task RemoveAsync(string category, string identifier);
        Task RemoveByPrefixAsync(string prefix);
    }
}
