using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a product category cache event consumer
/// </summary>
public partial class ProductCategoryCacheEventConsumer : CacheEventConsumer<ProductCategory>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(ProductCategory entity)
    {
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductCategoriesByProductPrefix, entity.ProductId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.CategoryProductsNumberPrefix);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductPricePrefix, entity.ProductId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductMultiplePricePrefix, entity.ProductId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.CategoryFeaturedProductsIdsPrefix, entity.CategoryId);
        await RemoveAsync(DoJoinCatalogDefaults.SpecificationAttributeOptionsByCategoryCacheKey, entity.CategoryId.ToString());
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ManufacturersByCategoryWithIdPrefix, entity.CategoryId);
    }
}