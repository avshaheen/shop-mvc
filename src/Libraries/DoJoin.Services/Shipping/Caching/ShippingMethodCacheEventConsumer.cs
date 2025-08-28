using DoJoin.Core.Domain.Shipping;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Shipping.Caching;

/// <summary>
/// Represents a shipping method cache event consumer
/// </summary>
public partial class ShippingMethodCacheEventConsumer : CacheEventConsumer<ShippingMethod>
{
}