using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a product attribute mapping cache event consumer
/// </summary>
public partial class ProductAttributeMappingCacheEventConsumer : CacheEventConsumer<ProductAttributeMapping>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(ProductAttributeMapping entity)
    {
        await RemoveAsync(DoJoinCatalogDefaults.ProductAttributeMappingsByProductCacheKey, entity.ProductId);
        await RemoveAsync(DoJoinCatalogDefaults.ProductAttributeValuesByAttributeCacheKey, entity);
        await RemoveAsync(DoJoinCatalogDefaults.ProductAttributeCombinationsByProductCacheKey, entity.ProductId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductMultiplePricePrefix, entity.ProductId);
    }
}