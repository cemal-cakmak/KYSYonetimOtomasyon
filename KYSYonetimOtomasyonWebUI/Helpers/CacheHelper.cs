using Microsoft.Extensions.Caching.Memory;

namespace KYSYonetimOtomasyonWebUI.Helpers
{
    /// <summary>
    /// Cache helper sınıfı - Sık kullanılan verileri cache'ler
    /// </summary>
    public static class CacheHelper
    {
        // Cache key'leri
        public const string OKULLAR_KEY = "Okullar";
        public const string ILCELER_KEY = "Ilceler";
        public const string DOKUMAN_TIPLERI_KEY = "DokumanTipleri";
        public const string IC_TETKIK_BELGELERI_KEY = "IcTetkikBelgeleri";
        public const string IC_TETKIK_GOREVLILERI_KEY = "IcTetkikGorevlileri";

        /// <summary>
        /// Cache seçenekleri - 30 dakika cache süresi
        /// </summary>
        public static MemoryCacheEntryOptions GetCacheOptions(int minutes = 30)
        {
            return new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(minutes),
                SlidingExpiration = TimeSpan.FromMinutes(10),
                Priority = CacheItemPriority.Normal
            };
        }

        /// <summary>
        /// Cache'den veri alır, yoksa oluşturur
        /// </summary>
        public static T GetOrSet<T>(IMemoryCache cache, string key, Func<T> getItem, int minutes = 30) where T : class
        {
            if (!cache.TryGetValue(key, out T? cachedItem))
            {
                cachedItem = getItem();
                if (cachedItem != null)
                {
                    cache.Set(key, cachedItem, GetCacheOptions(minutes));
                }
            }
            return cachedItem ?? getItem();
        }

        /// <summary>
        /// Cache'i temizler
        /// </summary>
        public static void Remove(IMemoryCache cache, string key)
        {
            cache.Remove(key);
        }

        /// <summary>
        /// Tüm cache'i temizler
        /// </summary>
        public static void ClearAll(IMemoryCache cache)
        {
            if (cache is MemoryCache memCache)
            {
                // MemoryCache'in Clear metodu yok, bu yüzden tüm key'leri manuel olarak temizliyoruz
                Remove(cache, OKULLAR_KEY);
                Remove(cache, ILCELER_KEY);
                Remove(cache, DOKUMAN_TIPLERI_KEY);
                Remove(cache, IC_TETKIK_BELGELERI_KEY);
                Remove(cache, IC_TETKIK_GOREVLILERI_KEY);
            }
        }
    }
}

