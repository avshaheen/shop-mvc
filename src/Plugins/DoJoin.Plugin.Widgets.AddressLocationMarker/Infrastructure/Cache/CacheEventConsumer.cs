using System.Threading.Tasks;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Domain;


namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Infrastructure.Cache
{
    /// <summary>
    /// Represents a MarkerLimitation cache event consumer
    /// </summary>
    public partial class MarkerLimitationCacheEventConsumer : CacheEventConsumer<MarkerLimitation>
    {
        /// <summary>
        /// 
        /// entity
        /// </summary>
        /// <param name="entity">Entity</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected override async Task ClearCacheAsync(MarkerLimitation entity)
        {
            await RemoveByPrefixAsync(CacheDefaults.MarkerLimitationPrefix);
            await base.ClearCacheAsync(entity);
        }
    }
    /// <summary>
    /// Represents a MarkerLimitationPoints cache event consumer
    /// </summary>
    public partial class MarkerLimitationPointsCacheEventConsumer : CacheEventConsumer<MarkerLimitationPoints>
    {
        /// <summary>
        /// 
        /// entity
        /// </summary>
        /// <param name="entity">Entity</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected override async Task ClearCacheAsync(MarkerLimitationPoints entity)
        {
            await RemoveByPrefixAsync(CacheDefaults.MarkerLimitationPrefix);
            await base.ClearCacheAsync(entity);
        }
    }
}
