using DoJoin.Core.Domain.Orders;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Orders.Caching;

/// <summary>
/// Represents a shopping cart item cache event consumer
/// </summary>
public partial class ShoppingCartItemCacheEventConsumer : CacheEventConsumer<ShoppingCartItem>
{
}