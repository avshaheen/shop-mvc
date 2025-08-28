using DoJoin.Core.Domain.Vendors;
using DoJoin.Services.Attributes;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Vendors.Caching;

/// <summary>
/// Represents a vendor attribute cache event consumer
/// </summary>
public partial class VendorAttributeCacheEventConsumer : CacheEventConsumer<VendorAttribute>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(VendorAttribute entity)
    {
        await RemoveAsync(DoJoinAttributeDefaults.AttributeValuesByAttributeCacheKey, nameof(VendorAttribute), entity);
    }
}