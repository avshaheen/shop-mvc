using DoJoin.Core.Domain.Vendors;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Vendors.Caching;

/// <summary>
/// Represents a vendor cache event consumer
/// </summary>
public partial class VendorCacheEventConsumer : CacheEventConsumer<Vendor>
{
}