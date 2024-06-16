namespace Infrastructure.Services.Cache
{
    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using StackExchange.Redis;

    public class RedisCacheService : IRedisCacheService
    {
        private readonly IDatabase _db;
        private readonly ILogger<RedisCacheService> _logger;
        private readonly ISubscriber _subscriber;
        private readonly IKeyGeneratorService _keyGenerator;

        public RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger, IKeyGeneratorService keyGenerator)
        {
            _db = redis.GetDatabase();
            _subscriber = redis.GetSubscriber();
            _logger = logger;
            _keyGenerator = keyGenerator;
        }

        public async Task SetHashAsync<T>(string category, string identifier, T value, TimeSpan? expiry = null)
        {
            var key = _keyGenerator.GenerateKey(category, identifier);
            var hashEntries = ConvertToHashEntries(value);

            await _db.HashSetAsync(key, hashEntries);
            if (expiry.HasValue) await _db.KeyExpireAsync(key, expiry);

            _logger.LogDebug("Stored {Key} in Redis as hash", key);
        }

        public async Task<T?> GetHashAsync<T>(string category, string identifier) where T : class, new()
        {
            var key = _keyGenerator.GenerateKey(category, identifier);
            var entries = await _db.HashGetAllAsync(key);

            return entries.Length == 0 ? default : ConvertFromHashEntries<T>(entries);
        }

        public async Task RemoveAsync(string category, string identifier)
        {
            var key = _keyGenerator.GenerateKey(category, identifier);
            await _db.KeyDeleteAsync(key);
            await _subscriber.PublishAsync("cache:invalidation", key);

            _logger.LogDebug("Cache removed for {Key}", key);
        }

        public async Task RemoveByPrefixAsync(string prefix)
        {
            var pattern = _keyGenerator.GenerateKey(prefix, "*");
            var endpoints = _db.Multiplexer.GetEndPoints();
            var keys = new List<RedisKey>();

            foreach (var endpoint in endpoints)
            {
                var server = _db.Multiplexer.GetServer(endpoint);
                await foreach (var key in server.KeysAsync(pattern: pattern))
                {
                    keys.Add(key);
                }
            }

            if (keys.Count > 0)
            {
                await _db.KeyDeleteAsync(keys.ToArray());
                await _subscriber.PublishAsync("cache:invalidation", prefix);
                _logger.LogDebug("Removed {Count} keys with prefix {Prefix}", keys.Count, prefix);
            }
        }

        private static HashEntry[] ConvertToHashEntries<T>(T obj)
        {
            var properties = typeof(T).GetProperties();
            var entries = new List<HashEntry>();

            foreach (var prop in properties)
            {
                var value = prop.GetValue(obj);
                if (value != null)
                    entries.Add(new HashEntry(prop.Name, value.ToString()));
            }

            return entries.ToArray();
        }

        private static T ConvertFromHashEntries<T>(HashEntry[] entries) where T : class, new()
        {
            var obj = new T();
            var type = typeof(T);

            foreach (var entry in entries)
            {
                var prop = type.GetProperty(entry.Name);
                if (prop != null && prop.CanWrite)
                {
                    var value = Convert.ChangeType(entry.Value.ToString(), prop.PropertyType);
                    prop.SetValue(obj, value);
                }
            }

            return obj;
        }
    }
}
