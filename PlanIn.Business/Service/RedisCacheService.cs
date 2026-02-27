using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace PlanIn.Business.Service
{
    public class RedisCacheService
    {
        private readonly IDistributedCache _cache;
        public RedisCacheService(IDistributedCache cache) => _cache = cache;

        public async Task SetCacheAsync(string key, string value, int minutes)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(minutes)
            };
            await _cache.SetStringAsync(key, value, options);
        }

        public async Task<string> GetCacheAsync(string key)
        {
            return await _cache.GetStringAsync(key);
        }

        public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> getData, int minutes)
        {
            var cached = await _cache.GetStringAsync(key);
            if (cached != null)
                return JsonSerializer.Deserialize<T>(cached);

            var data = await getData();
            var json = JsonSerializer.Serialize(data);
            await SetCacheAsync(key, json, minutes);
            return data;
        }
    }
}
