using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a specification attribute cache event consumer
/// </summary>
public partial class SpecificationAttributeCacheEventConsumer : CacheEventConsumer<SpecificationAttribute>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <param name="entityEventType">Entity event type</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(SpecificationAttribute entity, EntityEventType entityEventType)
    {
        await RemoveAsync(DoJoinCatalogDefaults.SpecificationAttributesWithOptionsCacheKey);

        if (entityEventType != EntityEventType.Insert)
        {
            await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductSpecificationAttributeAllByProductPrefix);
            await RemoveByPrefixAsync(DoJoinCatalogDefaults.SpecificationAttributeGroupByProductPrefix);
            await RemoveByPrefixAsync(DoJoinCatalogDefaults.FilterableSpecificationAttributeOptionsPrefix);
        }

        await base.ClearCacheAsync(entity, entityEventType);
    }
}