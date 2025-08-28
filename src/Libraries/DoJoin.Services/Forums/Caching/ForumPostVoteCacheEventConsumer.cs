using DoJoin.Core.Domain.Forums;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Forums.Caching;

/// <summary>
/// Represents a forum post vote cache event consumer
/// </summary>
public partial class ForumPostVoteCacheEventConsumer : CacheEventConsumer<ForumPostVote>
{
}