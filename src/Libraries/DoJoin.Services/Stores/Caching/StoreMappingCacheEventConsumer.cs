using DocumentFormat.OpenXml.Drawing.Diagrams;
using DoJoin.Core.Domain.Stores;
using DoJoin.Services.Caching;
using DoJoin.Services.Catalog;

namespace DoJoin.Services.Stores.Caching;

/// <summary>
/// Represents a store mapping cache event consumer
/// </summary>
public partial class StoreMappingCacheEventConsumer : CacheEventConsumer<StoreMapping>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(StoreMapping entity)
    {
        await RemoveAsync(DoJoinStoreDefaults.StoreMappingsCacheKey, entity.EntityId, entity.EntityName);
        await RemoveAsync(DoJoinStoreDefaults.StoreMappingIdsCacheKey, entity.EntityId, entity.EntityName);
        await RemoveAsync(DoJoinStoreDefaults.StoreMappingExistsCacheKey, entity.EntityName);

        if (entity.EntityName.Equals(nameof(Category)))
            await RemoveByPrefixAsync(DoJoinCatalogDefaults.ChildCategoryIdLookupByStorePrefix, entity.StoreId);
    }
}