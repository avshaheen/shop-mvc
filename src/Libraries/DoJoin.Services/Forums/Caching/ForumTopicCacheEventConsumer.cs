using DoJoin.Core.Domain.Forums;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Forums.Caching;

/// <summary>
/// Represents a forum topic cache event consumer
/// </summary>
public partial class ForumTopicCacheEventConsumer : CacheEventConsumer<ForumTopic>
{
}