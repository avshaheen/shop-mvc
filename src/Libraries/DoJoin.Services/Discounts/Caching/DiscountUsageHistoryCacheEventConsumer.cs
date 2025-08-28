using DoJoin.Core.Domain.Discounts;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Discounts.Caching;

/// <summary>
/// Represents a discount usage history cache event consumer
/// </summary>
public partial class DiscountUsageHistoryCacheEventConsumer : CacheEventConsumer<DiscountUsageHistory>
{
}