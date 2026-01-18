using Microsoft.Extensions.Caching.Memory;
using TechSolutions.Domain.Interfaces;

namespace TechSolutions.Infrastructure.Caching;

/// <summary>
/// In-memory cache service for development/testing when Redis is not available
/// </summary>
public class InMemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    private readonly HashSet<string> _keys = new();
    private readonly object _lock = new();

    public InMemoryCacheService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_cache.Get<T>(key));
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(5)
        };

        lock (_lock)
        {
            _keys.Add(key);
        }

        _cache.Set(key, value, options);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            _keys.Remove(key);
        }

        _cache.Remove(key);
        return Task.CompletedTask;
    }

    public Task RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default)
    {
        var regex = new System.Text.RegularExpressions.Regex(
            "^" + System.Text.RegularExpressions.Regex.Escape(pattern).Replace("\\*", ".*") + "$");

        List<string> keysToRemove;
        lock (_lock)
        {
            keysToRemove = _keys.Where(k => regex.IsMatch(k)).ToList();
        }

        foreach (var key in keysToRemove)
        {
            _cache.Remove(key);
            lock (_lock)
            {
                _keys.Remove(key);
            }
        }

        return Task.CompletedTask;
    }
}

