using DoJoin.Core.Domain.Orders;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Orders.Caching;

/// <summary>
/// Represents a return request action cache event consumer
/// </summary>
public partial class ReturnRequestActionCacheEventConsumer : CacheEventConsumer<ReturnRequestAction>
{
}