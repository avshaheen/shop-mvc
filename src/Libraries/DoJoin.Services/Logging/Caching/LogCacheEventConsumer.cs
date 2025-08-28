using DoJoin.Core.Domain.Logging;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Logging.Caching;

/// <summary>
/// Represents a log cache event consumer
/// </summary>
public partial class LogCacheEventConsumer : CacheEventConsumer<Log>
{
}