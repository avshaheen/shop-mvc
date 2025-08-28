using DoJoin.Core.Domain.Catalog;
using DoJoin.Core.Domain.Discounts;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Discounts.Caching;

/// <summary>
/// Represents a discount-category mapping cache event consumer
/// </summary>
public partial class DiscountCategoryMappingCacheEventConsumer : CacheEventConsumer<DiscountCategoryMapping>
{
    protected override async Task ClearCacheAsync(DiscountCategoryMapping entity)
    {
        await RemoveAsync(DoJoinDiscountDefaults.AppliedDiscountsCacheKey, nameof(Category), entity.EntityId);

        await base.ClearCacheAsync(entity);
    }
}