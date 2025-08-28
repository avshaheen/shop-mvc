using DoJoin.Core.Domain.Orders;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Orders.Caching;

/// <summary>
/// Represents a gift card cache event consumer
/// </summary>
public partial class GiftCardCacheEventConsumer : CacheEventConsumer<GiftCard>
{
}