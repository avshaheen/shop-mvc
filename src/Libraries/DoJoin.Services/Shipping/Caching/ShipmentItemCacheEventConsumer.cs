using DoJoin.Core.Domain.Shipping;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Shipping.Caching;

/// <summary>
/// Represents a shipment item cache event consumer
/// </summary>
public partial class ShipmentItemCacheEventConsumer : CacheEventConsumer<ShipmentItem>
{
}