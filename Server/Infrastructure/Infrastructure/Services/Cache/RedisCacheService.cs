namespace Infrastructure.Services.Cache
{
    using System;
    using System.Linq;
    using System.Text.Json;
    using System.Threading.Tasks;
    using System.Collections.Generic;

    using Microsoft.Extensions.Logging;

    using Application.Interfaces;

    using StackExchange.Redis;

    using Mapster;

    using Shared;

    public class RedisCacheService : IRedisCacheService
    {
        private readonly IDatabase _db;
        private readonly ILogger<RedisCacheService> _logger;
        private readonly ISubscriber _subscriber;
        private readonly IKeyGeneratorService _keyGenerator;
        private readonly JsonSerializerOptions _jsonOptions;

        public RedisCacheService(
            IConnectionMultiplexer redis,
            ILogger<RedisCacheService> logger,
            IKeyGeneratorService keyGenerator,
            JsonSerializerOptions jsonOptions)
        {
            _db = redis.GetDatabase();
            _subscriber = redis.GetSubscriber();
            _logger = logger;
            _keyGenerator = keyGenerator;
            _jsonOptions = jsonOptions;
        }

        /// <summary>
        /// Sets an object, list, or PaginatedResult<T> in Redis.
        /// </summary>
        public async Task SetAsync<T>(string category, string identifier, T value, TimeSpan? expiry = null)
        {
            var key = _keyGenerator.GenerateKey(category, identifier);

            try
            {
                if (typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(PaginatedResult<>))
                {
                    var json = JsonSerializer.Serialize(value, _jsonOptions);
                    await _db.StringSetAsync(key, json, expiry);
                }
                else if (value is IEnumerable<object> || value is object)
                {
                    var json = JsonSerializer.Serialize(value, _jsonOptions);
                    await _db.StringSetAsync(key, json, expiry);
                }
                else
                {
                    var hashEntries = ConvertToHashEntries(value);
                    await _db.HashSetAsync(key, hashEntries);
                }

                if (expiry.HasValue) await _db.KeyExpireAsync(key, expiry);
                _logger.LogDebug("Stored {Key} in Redis", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error storing {Key} in Redis", key);
                throw;
            }
        }

        /// <summary>
        /// Retrieves an object, list, or PaginatedResult<T> from Redis.
        /// </summary>
        public async Task<T?> GetAsync<T>(string category, string identifier) where T : class, new()
        {
            var key = _keyGenerator.GenerateKey(category, identifier);

            try
            {
                if (typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(PaginatedResult<>))
                {
                    var json = await _db.StringGetAsync(key);
                    return json.HasValue ? JsonSerializer.Deserialize<T>(json, _jsonOptions) : null;
                }
                else if (typeof(T).IsAssignableTo(typeof(IEnumerable<object>)) || typeof(T).IsAssignableTo(typeof(object)))
                {
                    var json = await _db.StringGetAsync(key);
                    return json.HasValue ? JsonSerializer.Deserialize<T>(json, _jsonOptions) : null;
                }
                else
                {
                    var entries = await _db.HashGetAllAsync(key);
                    return entries.Length == 0 ? default : ConvertFromHashEntries<T>(entries);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving {Key} from Redis", key);
                return default;
            }
        }

        /// <summary>
        /// Converts an object to Redis HashEntry[]. Used for normal DTOs.
        /// </summary>
        private HashEntry[] ConvertToHashEntries<T>(T obj)
        {
            var dictionary = obj.Adapt<Dictionary<string, string>>();
            return dictionary.Select(kvp => new HashEntry(kvp.Key, kvp.Value)).ToArray();
        }

        /// <summary>
        /// Converts Redis HashEntry[] back to an object.
        /// </summary>
        private T ConvertFromHashEntries<T>(HashEntry[] entries) where T : class, new()
        {
            var dictionary = entries.ToDictionary(
                entry => entry.Name.ToString(),
                entry => entry.Value.ToString());

            try
            {
                return dictionary.Adapt<T>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adapting hash entries to {TypeName}", typeof(T).Name);
                throw;
            }
        }

        /// <summary>
        /// Removes a specific cache entry and notifies subscribers.
        /// </summary>
        public async Task RemoveAsync(string category, string identifier)
        {
            var key = _keyGenerator.GenerateKey(category, identifier);

            try
            {
                await _db.KeyDeleteAsync(key);
                await _subscriber.PublishAsync("cache:invalidation", key);
                _logger.LogDebug("Cache removed for {Key}", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing {Key} from Redis", key);
            }
        }

        /// <summary>
        /// Removes cache entries based on a prefix (pattern matching).
        /// </summary>
        public async Task RemoveByPrefixAsync(string prefix)
        {
            var pattern = _keyGenerator.GenerateKey(prefix, "*");
            var endpoints = _db.Multiplexer.GetEndPoints();
            var keys = new List<RedisKey>();

            try
            {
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing keys with prefix {Prefix} from Redis", prefix);
            }
        }
    }
}