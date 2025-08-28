using DoJoin.Core.Domain.Orders;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Orders.Caching;

/// <summary>
/// Represents an order note cache event consumer
/// </summary>
public partial class OrderNoteCacheEventConsumer : CacheEventConsumer<OrderNote>
{
}