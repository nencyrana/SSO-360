using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using ZiggyCreatures.Caching.Fusion;

namespace Crosslog.Crossdesk360.Common.Services;

public class CacheService(IFusionCache fusionCache) : ICacheService
{

    public async Task<T?> GetOrSetAsync<T>(string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan duration,
        CancellationToken token = default)
    {
        await SetExpireInfoAsync(key, duration, token: token);
        return await fusionCache.GetOrSetAsync<T>(key, factory, duration, token: token);
    }

    public async Task<T?> GetOrSetAsync<T>(string key,
       Func<CancellationToken, Task<T>> factory,
       CancellationToken token = default)
    {
        TimeSpan duration = TimeSpan.FromHours(1);
        await SetExpireInfoAsync(key, duration, token: token);
        return await fusionCache.GetOrSetAsync<T>(key, factory, duration, token: token);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan duration, CancellationToken token = default)
    {
        await fusionCache.SetAsync<T>(key, value, duration, token: token);
    }

    public async Task SetAsync<T>(string key, T value, CancellationToken token = default)
    {
        TimeSpan duration = TimeSpan.FromHours(1);
        await SetExpireInfoAsync(key, duration , token);
        await fusionCache.SetAsync<T>(key, value, duration, token: token);
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken token = default)
    {
        return await fusionCache.TryGetAsync<T>(key, token: token);
    }

    public async Task<T?> GetOrDefaultAsync<T>(string key, CancellationToken token = default)
    {
        return await fusionCache.GetOrDefaultAsync<T>(key, token: token);
    }

    public async Task RemoveAsync(string key, CancellationToken token = default)
    {
        await fusionCache.RemoveAsync(key, token: token);
        await fusionCache.RemoveAsync($"CACHE_EXP_{key}", token: token);
    }
    public async Task<string> UpdateVersionAsync(string versionKey, CancellationToken ctx = default)
    {
        const string versionStorageKey = "CacheVersions";

        var existingData = await GetOrDefaultAsync<Dictionary<string, string>?>(versionStorageKey, token: ctx);

        var cacheVersion = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss");

        if (existingData != null)
        {
            existingData[versionKey] = cacheVersion;
        }
        else
        {
            existingData = new Dictionary<string, string>
            {
                { versionKey, cacheVersion }
            };
        }
        TimeSpan duration = TimeSpan.FromHours(1);
        await SetExpireInfoAsync(versionKey, duration, token: ctx);
        await fusionCache.SetAsync<Dictionary<string, string>>(versionStorageKey, existingData, duration, token: ctx);

        return cacheVersion;
    }
    private async Task SetExpireInfoAsync(string key, TimeSpan duration, CancellationToken token = default)
    {
        await RemoveAsync(key, token);

        var createdAt = DateTime.UtcNow;
        var expireAt = createdAt.Add(duration);

        var timestamps = new CacheExpiryResult
        {
            CreatedAt = createdAt,
            ExpireAt = expireAt
        };
        string metaKey = $"CACHE_EXP_{key}";
        await fusionCache.SetAsync(metaKey, timestamps, duration, token: token);
    }
}
