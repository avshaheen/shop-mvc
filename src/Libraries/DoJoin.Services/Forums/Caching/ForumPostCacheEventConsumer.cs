using DoJoin.Core.Domain.Forums;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Forums.Caching;

/// <summary>
/// Represents a forum post cache event consumer
/// </summary>
public partial class ForumPostCacheEventConsumer : CacheEventConsumer<ForumPost>
{
}