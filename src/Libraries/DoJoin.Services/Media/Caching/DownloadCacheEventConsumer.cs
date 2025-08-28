using DoJoin.Core.Domain.Media;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Media.Caching;

/// <summary>
/// Represents a download cache event consumer
/// </summary>
public partial class DownloadCacheEventConsumer : CacheEventConsumer<Download>
{
}