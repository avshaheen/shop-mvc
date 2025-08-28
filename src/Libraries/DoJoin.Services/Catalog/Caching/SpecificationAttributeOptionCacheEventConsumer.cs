using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a specification attribute option cache event consumer
/// </summary>
public partial class SpecificationAttributeOptionCacheEventConsumer : CacheEventConsumer<SpecificationAttributeOption>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <param name="entityEventType">Entity event type</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(SpecificationAttributeOption entity, EntityEventType entityEventType)
    {
        await RemoveAsync(DoJoinCatalogDefaults.SpecificationAttributesWithOptionsCacheKey);
        await RemoveAsync(DoJoinCatalogDefaults.SpecificationAttributeOptionsCacheKey, entity.SpecificationAttributeId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductSpecificationAttributeAllByProductPrefix);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.FilterableSpecificationAttributeOptionsPrefix);

        if (entityEventType == EntityEventType.Delete)
            await RemoveByPrefixAsync(DoJoinCatalogDefaults.SpecificationAttributeGroupByProductPrefix);

        await base.ClearCacheAsync(entity, entityEventType);
    }
}