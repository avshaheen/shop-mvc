using DoJoin.Core.Domain.Polls;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Polls.Caching;

/// <summary>
/// Represents a poll voting record cache event consumer
/// </summary>
public partial class PollVotingRecordCacheEventConsumer : CacheEventConsumer<PollVotingRecord>
{
}