using DoJoin.Core.Domain.Shipping;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Shipping.Caching;

/// <summary>
/// Represents a shipment cache event consumer
/// </summary>
public partial class ShipmentCacheEventConsumer : CacheEventConsumer<Shipment>
{
}