using DoJoin.Core.Domain.Polls;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Polls.Caching;

/// <summary>
/// Represents a poll answer cache event consumer
/// </summary>
public partial class PollAnswerCacheEventConsumer : CacheEventConsumer<PollAnswer>
{
}