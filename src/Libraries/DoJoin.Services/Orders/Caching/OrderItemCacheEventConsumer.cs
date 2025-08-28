using DoJoin.Core.Domain.Orders;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Orders.Caching;

/// <summary>
/// Represents an order item cache event consumer
/// </summary>
public partial class OrderItemCacheEventConsumer : CacheEventConsumer<OrderItem>
{
}