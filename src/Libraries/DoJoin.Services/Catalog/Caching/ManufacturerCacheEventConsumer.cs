using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;
using DoJoin.Services.Discounts;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a manufacturer cache event consumer
/// </summary>
public partial class ManufacturerCacheEventConsumer : CacheEventConsumer<Manufacturer>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <param name="entityEventType">Entity event type</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(Manufacturer entity, EntityEventType entityEventType)
    {
        await RemoveByPrefixAsync(DoJoinDiscountDefaults.ManufacturerIdsPrefix);

        if (entityEventType != EntityEventType.Insert)
        {
            await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductManufacturersPrefix);
            await RemoveByPrefixAsync(DoJoinCatalogDefaults.ManufacturersByCategoryPrefix);
        }

        if (entityEventType == EntityEventType.Delete)
            await RemoveAsync(DoJoinCatalogDefaults.SpecificationAttributeOptionsByManufacturerCacheKey, entity);

        await RemoveAsync(DoJoinDiscountDefaults.AppliedDiscountsCacheKey, nameof(Manufacturer), entity);

        await base.ClearCacheAsync(entity, entityEventType);
    }
}