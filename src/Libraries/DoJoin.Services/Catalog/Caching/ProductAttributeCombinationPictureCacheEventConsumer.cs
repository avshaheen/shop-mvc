using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a product attribute combination picture cache event consumer
/// </summary>
public partial class ProductAttributeCombinationPictureCacheEventConsumer : CacheEventConsumer<ProductAttributeCombinationPicture>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(ProductAttributeCombinationPicture entity)
    {
        await RemoveAsync(DoJoinCatalogDefaults.ProductAttributeCombinationPicturesByCombinationCacheKey, entity.ProductAttributeCombinationId);
    }
}