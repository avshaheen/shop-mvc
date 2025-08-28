using DoJoin.Core.Domain.Forums;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Forums.Caching;

/// <summary>
/// Represents a forum subscription cache event consumer
/// </summary>
public partial class ForumSubscriptionCacheEventConsumer : CacheEventConsumer<ForumSubscription>
{
}