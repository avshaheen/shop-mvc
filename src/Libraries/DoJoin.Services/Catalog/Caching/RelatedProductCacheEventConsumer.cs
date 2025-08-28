using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a related product cache event consumer
/// </summary>
public partial class RelatedProductCacheEventConsumer : CacheEventConsumer<RelatedProduct>
{
    /// <summary>
    /// entity
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(RelatedProduct entity)
    {
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.RelatedProductsPrefix, entity.ProductId1);
    }
}