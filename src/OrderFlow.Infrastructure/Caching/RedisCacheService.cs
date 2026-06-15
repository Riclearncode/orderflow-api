using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OrderFlow.Application.Common.Interfaces;
using StackExchange.Redis;

namespace OrderFlow.Infrastructure.Caching;

public sealed class RedisCacheService : ICacheService, IAsyncDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly string? _connectionString;
    private readonly ILogger<RedisCacheService> _logger;
    private readonly SemaphoreSlim _connectionLock = new(1, 1);
    private ConnectionMultiplexer? _connection;

    public RedisCacheService(
        IConfiguration configuration,
        ILogger<RedisCacheService> logger)
    {
        _connectionString = configuration.GetConnectionString("Redis");
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(
        string key,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var database = await GetDatabaseAsync(cancellationToken);
            if (database is null)
            {
                return default;
            }

            var cachedValue = await database.StringGetAsync(key);
            if (!cachedValue.HasValue)
            {
                _logger.LogInformation("Cache miss for key {CacheKey}.", key);
                return default;
            }

            _logger.LogInformation("Cache hit for key {CacheKey}.", key);
            return JsonSerializer.Deserialize<T>(cachedValue.ToString(), JsonOptions);
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(exception, "Could not deserialize cache value for key {CacheKey}.", key);
            await RemoveAsync(key, cancellationToken);
            return default;
        }
        catch (Exception exception) when (IsRedisException(exception))
        {
            _logger.LogWarning(exception, "Redis get failed for key {CacheKey}. Falling back to database.", key);
            return default;
        }
    }

    public async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan expiration,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var database = await GetDatabaseAsync(cancellationToken);
            if (database is null)
            {
                return;
            }

            var serializedValue = JsonSerializer.Serialize(value, JsonOptions);
            await database.StringSetAsync(key, serializedValue, expiration);
        }
        catch (Exception exception) when (exception is JsonException || IsRedisException(exception))
        {
            _logger.LogWarning(exception, "Redis set failed for key {CacheKey}.", key);
        }
    }

    public async Task RemoveAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var database = await GetDatabaseAsync(cancellationToken);
            if (database is null)
            {
                return;
            }

            await database.KeyDeleteAsync(key);
        }
        catch (Exception exception) when (IsRedisException(exception))
        {
            _logger.LogWarning(exception, "Redis remove failed for key {CacheKey}.", key);
        }
    }

    public async Task RemoveByPrefixAsync(
        string prefix,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var connection = await GetConnectionAsync(cancellationToken);
            if (connection is null)
            {
                return;
            }

            var keys = new HashSet<RedisKey>();
            foreach (var endpoint in connection.GetEndPoints())
            {
                var server = connection.GetServer(endpoint);
                if (!server.IsConnected)
                {
                    continue;
                }

                foreach (var key in server.Keys(pattern: $"{prefix}*", pageSize: 500))
                {
                    keys.Add(key);
                }
            }

            if (keys.Count == 0)
            {
                return;
            }

            var database = connection.GetDatabase();
            await database.KeyDeleteAsync(keys.ToArray());
            _logger.LogInformation("Removed {CacheKeyCount} cache keys with prefix {CachePrefix}.", keys.Count, prefix);
        }
        catch (Exception exception) when (IsRedisException(exception))
        {
            _logger.LogWarning(exception, "Redis prefix remove failed for prefix {CachePrefix}.", prefix);
        }
    }

    public async ValueTask DisposeAsync()
    {
        _connectionLock.Dispose();

        if (_connection is not null)
        {
            await _connection.CloseAsync();
            _connection.Dispose();
        }
    }

    private async Task<IDatabase?> GetDatabaseAsync(CancellationToken cancellationToken)
    {
        var connection = await GetConnectionAsync(cancellationToken);
        return connection?.GetDatabase();
    }

    private async Task<ConnectionMultiplexer?> GetConnectionAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            _logger.LogWarning("Redis connection string is missing. Cache is disabled.");
            return null;
        }

        if (_connection?.IsConnected == true)
        {
            return _connection;
        }

        await _connectionLock.WaitAsync(cancellationToken);
        try
        {
            if (_connection?.IsConnected == true)
            {
                return _connection;
            }

            _connection?.Dispose();
            var options = ConfigurationOptions.Parse(_connectionString);
            options.AbortOnConnectFail = false;
            options.ConnectRetry = 1;
            options.ConnectTimeout = 1_000;
            options.SyncTimeout = 1_000;
            options.AsyncTimeout = 1_000;

            _connection = await ConnectionMultiplexer.ConnectAsync(options);
            return _connection;
        }
        catch (Exception exception) when (IsRedisException(exception))
        {
            _logger.LogWarning(exception, "Could not connect to Redis. Cache is disabled for this request.");
            return null;
        }
        finally
        {
            _connectionLock.Release();
        }
    }

    private static bool IsRedisException(Exception exception)
    {
        return exception is RedisException
            or TimeoutException
            or ObjectDisposedException
            or InvalidOperationException
            or NotSupportedException
            or FormatException
            or System.IO.IOException
            or System.Net.Sockets.SocketException;
    }
}
