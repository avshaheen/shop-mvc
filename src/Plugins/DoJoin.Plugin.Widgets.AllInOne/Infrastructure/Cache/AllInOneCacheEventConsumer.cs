using DoJoin.Core.Caching;
using DoJoin.Core.Events;
using DoJoin.Plugin.Widgets.AllInOne.Domain;
using DoJoin.Services.Events;
using System.Threading.Tasks;

namespace DoJoin.Plugin.Widgets.AllInOne.Infrastructure.Cache
{
    /// <summary>
    /// Represents a related product cache event consumer
    /// </summary>
    public partial class AllInOneCacheEventConsumer :
        //vendors
        IConsumer<EntityInsertedEvent<AllInOneObject>>,
        IConsumer<EntityUpdatedEvent<AllInOneObject>>,
        IConsumer<EntityDeletedEvent<AllInOneObject>>
    {
        #region Fields

        private readonly IStaticCacheManager _staticCacheManager;

        #endregion

        #region Ctor

        public AllInOneCacheEventConsumer(
            IStaticCacheManager staticCacheManager)
        {
            _staticCacheManager = staticCacheManager;
        }

        #endregion


        public async Task HandleEventAsync(EntityInsertedEvent<AllInOneObject> eventMessage)
        {
           
            await _staticCacheManager.RemoveByPrefixAsync(CacheDefaults.AllInOnePrefixCacheKey);
        }
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task HandleEventAsync(EntityUpdatedEvent<AllInOneObject> eventMessage)
        {
            await _staticCacheManager.RemoveByPrefixAsync(CacheDefaults.AllInOnePrefixCacheKey);
        }
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task HandleEventAsync(EntityDeletedEvent<AllInOneObject> eventMessage)
        {
            await _staticCacheManager.RemoveByPrefixAsync(CacheDefaults.AllInOnePrefixCacheKey);
        }
    }
}
