using System.Text.Json;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using StudentFeeLedger.Application.Common.Interfaces;

namespace StudentFeeLedger.Infrastructure.Caching;

public sealed class RedisCacheService : ICacheService
{
    private readonly IConnectionMultiplexer _connectionMultiplexer;
    private readonly ILogger<RedisCacheService> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public RedisCacheService(
        IConnectionMultiplexer connectionMultiplexer,
        ILogger<RedisCacheService> logger)
    {
        _connectionMultiplexer = connectionMultiplexer;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        if (!_connectionMultiplexer.IsConnected)
        {
            _logger.LogWarning("Redis is not connected. Cache GET skipped for key {CacheKey}.", key);
            return default;
        }

        try
        {
            var value = await _connectionMultiplexer.GetDatabase().StringGetAsync(key);
            if (value.IsNullOrEmpty)
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(value.ToString(), JsonOptions);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            _logger.LogWarning(ex, "Redis GET failed for key {CacheKey}. Falling back to source.", key);
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
    {
        if (!_connectionMultiplexer.IsConnected)
        {
            _logger.LogWarning("Redis is not connected. Cache SET skipped for key {CacheKey}.", key);
            return;
        }

        try
        {
            var serialized = JsonSerializer.Serialize(value, JsonOptions);
            var expiration = expiry.HasValue ? (Expiration)expiry.Value : Expiration.Default;
            await _connectionMultiplexer.GetDatabase().StringSetAsync(key, serialized, expiration);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            _logger.LogWarning(ex, "Redis SET failed for key {CacheKey}. Continuing without cache.", key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        if (!_connectionMultiplexer.IsConnected)
        {
            _logger.LogWarning("Redis is not connected. Cache REMOVE skipped for key {CacheKey}.", key);
            return;
        }

        try
        {
            await _connectionMultiplexer.GetDatabase().KeyDeleteAsync(key);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            _logger.LogWarning(ex, "Redis REMOVE failed for key {CacheKey}.", key);
        }
    }
}
