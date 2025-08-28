using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Customers.Caching;

/// <summary>
/// Represents a reward point history cache event consumer
/// </summary>
public partial class RewardPointsHistoryCacheEventConsumer : CacheEventConsumer<RewardPointsHistory>
{
}