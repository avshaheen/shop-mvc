using DoJoin.Core.Domain.Catalog;
using DoJoin.Core.Domain.Discounts;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Discounts.Caching;

/// <summary>
/// Represents a discount-manufacturer mapping cache event consumer
/// </summary>
public partial class DiscountManufacturerMappingCacheEventConsumer : CacheEventConsumer<DiscountManufacturerMapping>
{
    protected override async Task ClearCacheAsync(DiscountManufacturerMapping entity)
    {
        await RemoveAsync(DoJoinDiscountDefaults.AppliedDiscountsCacheKey, nameof(Manufacturer), entity.EntityId);

        await base.ClearCacheAsync(entity);
    }
}