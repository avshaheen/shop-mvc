using DoJoin.Core.Domain.Logging;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Logging.Caching;

/// <summary>
/// Represents an activity log cache event consumer
/// </summary>
public partial class ActivityLogCacheEventConsumer : CacheEventConsumer<ActivityLog>
{
}