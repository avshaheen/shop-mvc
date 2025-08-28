using DoJoin.Core.Domain.Orders;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Orders.Caching;

/// <summary>
/// Represents a order cache event consumer
/// </summary>
public partial class OrderCacheEventConsumer : CacheEventConsumer<Order>
{
}