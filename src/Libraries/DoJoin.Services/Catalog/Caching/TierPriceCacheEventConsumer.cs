using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a tier price cache event consumer
/// </summary>
public partial class TierPriceCacheEventConsumer : CacheEventConsumer<TierPrice>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(TierPrice entity)
    {
        await RemoveAsync(DoJoinCatalogDefaults.TierPricesByProductCacheKey, entity.ProductId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductPricePrefix, entity.ProductId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductMultiplePricePrefix, entity.ProductId);
    }
}