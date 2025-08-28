using DoJoin.Core.Domain.Logging;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Logging.Caching;

/// <summary>
/// Represents a activity log type cache event consumer
/// </summary>
public partial class ActivityLogTypeCacheEventConsumer : CacheEventConsumer<ActivityLogType>
{
}