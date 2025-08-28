using DoJoin.Core.Domain.Gdpr;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Gdpr.Caching;

/// <summary>
/// Represents a GDPR log cache event consumer
/// </summary>
public partial class GdprLogCacheEventConsumer : CacheEventConsumer<GdprLog>
{
}