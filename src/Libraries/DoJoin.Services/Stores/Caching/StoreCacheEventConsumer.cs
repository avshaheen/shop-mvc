using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Orders;
using DoJoin.Core.Domain.Stores;
using DoJoin.Services.Caching;
using DoJoin.Services.Localization;

namespace DoJoin.Services.Stores.Caching;

/// <summary>
/// Represents a store cache event consumer
/// </summary>
public partial class StoreCacheEventConsumer : CacheEventConsumer<Store>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(Store entity)
    {
        await RemoveByPrefixAsync(DoJoinEntityCacheDefaults<ShoppingCartItem>.AllPrefix);
        await RemoveByPrefixAsync(DoJoinLocalizationDefaults.LanguagesByStorePrefix, entity);
    }
}