using DoJoin.Core.Domain.Orders;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Orders.Caching;

/// <summary>
/// Represents a recurring payment cache event consumer
/// </summary>
public partial class RecurringPaymentCacheEventConsumer : CacheEventConsumer<RecurringPayment>
{
}