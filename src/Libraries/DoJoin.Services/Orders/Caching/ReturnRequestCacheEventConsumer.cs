using DoJoin.Core.Domain.Orders;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Orders.Caching;

/// <summary>
/// Represents a return request cache event consumer
/// </summary>
public partial class ReturnRequestCacheEventConsumer : CacheEventConsumer<ReturnRequest>
{
}