using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a product specification attribute cache event consumer
/// </summary>
public partial class ProductSpecificationAttributeCacheEventConsumer : CacheEventConsumer<ProductSpecificationAttribute>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(ProductSpecificationAttribute entity)
    {
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductSpecificationAttributeByProductPrefix, entity.ProductId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.FilterableSpecificationAttributeOptionsPrefix);
        await RemoveAsync(DoJoinCatalogDefaults.SpecificationAttributeGroupByProductCacheKey, entity.ProductId);
    }
}