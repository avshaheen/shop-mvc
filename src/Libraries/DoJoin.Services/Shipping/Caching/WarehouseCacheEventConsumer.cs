using DoJoin.Core.Domain.Shipping;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Shipping.Caching;

/// <summary>
/// Represents a warehouse cache event consumer
/// </summary>
public partial class WarehouseCacheEventConsumer : CacheEventConsumer<Warehouse>
{
}