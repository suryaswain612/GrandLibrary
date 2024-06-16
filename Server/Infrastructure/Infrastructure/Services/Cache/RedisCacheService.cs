namespace Infrastructure.Services.Cache
{
    using System;
    using System.Threading.Tasks;
    using System.Collections.Generic;

    using Microsoft.Extensions.Logging;

    using StackExchange.Redis;

    public class RedisCacheService
    {
        private readonly IDatabase _db;
        private readonly ILogger<RedisCacheService> _logger;
        private readonly ISubscriber _subscriber;
        private readonly KeyGeneratorService _keyGenerator;

        public RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger, KeyGeneratorService keyGenerator)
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
    }
}
