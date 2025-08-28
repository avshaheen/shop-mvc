using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a product manufacturer cache event consumer
/// </summary>
public partial class ProductManufacturerCacheEventConsumer : CacheEventConsumer<ProductManufacturer>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(ProductManufacturer entity)
    {
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductManufacturersByProductPrefix, entity.ProductId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductPricePrefix, entity.ProductId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductMultiplePricePrefix, entity.ProductId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ManufacturerFeaturedProductIdsPrefix, entity.ManufacturerId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ManufacturersByCategoryPrefix);
        await RemoveAsync(DoJoinCatalogDefaults.SpecificationAttributeOptionsByManufacturerCacheKey, entity.ManufacturerId.ToString());
    }
}