using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a product attribute cache event consumer
/// </summary>
public partial class ProductAttributeCacheEventConsumer : CacheEventConsumer<ProductAttribute>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <param name="entityEventType">Entity event type</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(ProductAttribute entity, EntityEventType entityEventType)
    {
        if (entityEventType == EntityEventType.Insert)
            await RemoveAsync(DoJoinCatalogDefaults.ProductAttributeValuesByAttributeCacheKey, entity);

        if (entityEventType == EntityEventType.Delete)
        {
            await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductAttributeMappingsByProductPrefix);
            await RemoveByPrefixAsync(DoJoinEntityCacheDefaults<ProductAttributeMapping>.ByIdPrefix);
        }
        await base.ClearCacheAsync(entity, entityEventType);
    }
}