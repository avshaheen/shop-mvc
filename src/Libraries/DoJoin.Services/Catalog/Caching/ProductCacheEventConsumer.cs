using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Core.Domain.Orders;
using DoJoin.Services.Caching;
using DoJoin.Services.Discounts;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a product cache event consumer
/// </summary>
public partial class ProductCacheEventConsumer : CacheEventConsumer<Product>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <param name="entityEventType">Entity event type</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(Product entity, EntityEventType entityEventType)
    {
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductManufacturersByProductPrefix, entity);
        await RemoveAsync(DoJoinCatalogDefaults.ProductsHomepageCacheKey);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductPricePrefix, entity);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductMultiplePricePrefix, entity);
        await RemoveByPrefixAsync(DoJoinEntityCacheDefaults<ShoppingCartItem>.AllPrefix);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.FeaturedProductIdsPrefix);

        if (entityEventType == EntityEventType.Delete)
        {
            await RemoveByPrefixAsync(DoJoinCatalogDefaults.FilterableSpecificationAttributeOptionsPrefix);
            await RemoveByPrefixAsync(DoJoinCatalogDefaults.ManufacturersByCategoryPrefix);
        }

        await RemoveAsync(DoJoinDiscountDefaults.AppliedDiscountsCacheKey, nameof(Product), entity);

        await base.ClearCacheAsync(entity, entityEventType);
    }
}