using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a product attribute combination cache event consumer
/// </summary>
public partial class ProductAttributeCombinationCacheEventConsumer : CacheEventConsumer<ProductAttributeCombination>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(ProductAttributeCombination entity)
    {
        await RemoveAsync(DoJoinCatalogDefaults.ProductAttributeMappingsByProductCacheKey, entity.ProductId);
        await RemoveAsync(DoJoinCatalogDefaults.ProductAttributeCombinationsByProductCacheKey, entity.ProductId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductMultiplePricePrefix, entity.ProductId);
    }
}