using DoJoin.Core.Domain.Topics;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Topics.Caching;

/// <summary>
/// Represents a topic template cache event consumer
/// </summary>
public partial class TopicTemplateCacheEventConsumer : CacheEventConsumer<TopicTemplate>
{
}