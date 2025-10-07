using Microsoft.Extensions.Caching.Memory;
using Q10.TaskManager.Infrastructure.Interfaces;

namespace Q10.TaskManager.Infrastructure.Repositories
{
    public class CacheRepository: ICacheRepository
    {
        private readonly IMemoryCache _memoryCache;

        public CacheRepository(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public string Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            return _memoryCache.Get<string>(key);
        }

        public void Set(string key, string value)
        {
            if (string.IsNullOrEmpty(key)) return;
            _memoryCache.Set(key, value, TimeSpan.FromMinutes(3));
        }

        public void Remove(string key)
        {
            if (string.IsNullOrEmpty(key)) return;
            _memoryCache.Remove(key);
        }

        public bool Exists(string key)
        {
            if (string.IsNullOrEmpty(key)) return false;
            return _memoryCache.TryGetValue(key, out _);
        }
    }
}
