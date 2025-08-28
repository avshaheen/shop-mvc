using DoJoin.Core.Domain.Catalog;
using DoJoin.Core.Domain.Discounts;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Discounts.Caching;

/// <summary>
/// Represents a discount-product mapping cache event consumer
/// </summary>
public partial class DiscountProductMappingCacheEventConsumer : CacheEventConsumer<DiscountProductMapping>
{
    protected override async Task ClearCacheAsync(DiscountProductMapping entity)
    {
        await RemoveAsync(DoJoinDiscountDefaults.AppliedDiscountsCacheKey, nameof(Product), entity.EntityId);

        await base.ClearCacheAsync(entity);
    }
}