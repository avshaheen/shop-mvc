using DoJoin.Core.Domain.Discounts;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Discounts.Caching;

/// <summary>
/// Represents a discount cache event consumer
/// </summary>
public partial class DiscountCacheEventConsumer : CacheEventConsumer<Discount>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(Discount entity)
    {
        await RemoveAsync(DoJoinDiscountDefaults.DiscountRequirementsByDiscountCacheKey, entity);
        await RemoveByPrefixAsync(DoJoinDiscountDefaults.CategoryIdsByDiscountPrefix, entity);
        await RemoveByPrefixAsync(DoJoinDiscountDefaults.ManufacturerIdsByDiscountPrefix, entity);
        await RemoveByPrefixAsync(DoJoinDiscountDefaults.AppliedDiscountsCachePrefix);
    }
}