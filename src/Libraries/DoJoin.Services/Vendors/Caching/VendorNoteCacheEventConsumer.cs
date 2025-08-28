using DoJoin.Core.Domain.Vendors;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Vendors.Caching;

/// <summary>
/// Represents a vendor note cache event consumer
/// </summary>
public partial class VendorNoteCacheEventConsumer : CacheEventConsumer<VendorNote>
{
}