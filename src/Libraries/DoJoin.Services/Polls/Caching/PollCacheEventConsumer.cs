using DoJoin.Core.Domain.Polls;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Polls.Caching;

/// <summary>
/// Represents a poll cache event consumer
/// </summary>
public partial class PollCacheEventConsumer : CacheEventConsumer<Poll>
{
}