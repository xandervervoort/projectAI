using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace IP.BL.AI.Services;

public class AiRateLimitService
{
    private readonly IDistributedCache _cache;
    private readonly int _maxCallsPerWindow;
    private readonly TimeSpan _windowDuration;

    private const string KeyPrefix = "ai_ratelimit:";

    public AiRateLimitService(IDistributedCache cache, int maxCallsPerWindow = 20, int windowMinutes = 60)
    {
        _cache = cache;
        _maxCallsPerWindow = maxCallsPerWindow;
        _windowDuration = TimeSpan.FromMinutes(windowMinutes);
    }

    public async Task<bool> IsLimitReachedAsync(string userId)
    {
        var key  = KeyPrefix + userId;
        var data = await _cache.GetStringAsync(key);

        var entry = data is not null
            ? JsonSerializer.Deserialize<RateLimitEntry>(data)!
            : new RateLimitEntry { Count = 0, WindowStart = DateTime.UtcNow };

        if (DateTime.UtcNow - entry.WindowStart > _windowDuration)
            entry = new RateLimitEntry { Count = 0, WindowStart = DateTime.UtcNow };

        return entry.Count >= _maxCallsPerWindow;
    }

    public async Task RegisterCallAsync(string userId)
    {
        var key  = KeyPrefix + userId;
        var data = await _cache.GetStringAsync(key);

        var entry = data is not null
            ? JsonSerializer.Deserialize<RateLimitEntry>(data)!
            : new RateLimitEntry { Count = 0, WindowStart = DateTime.UtcNow };

        if (DateTime.UtcNow - entry.WindowStart > _windowDuration)
            entry = new RateLimitEntry { Count = 0, WindowStart = DateTime.UtcNow };

        entry.Count++;

        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _windowDuration
        };

        await _cache.SetStringAsync(key, JsonSerializer.Serialize(entry), options);
    }

    private class RateLimitEntry
    {
        public int Count { get; set; }
        public DateTime WindowStart { get; set; }
    }
}