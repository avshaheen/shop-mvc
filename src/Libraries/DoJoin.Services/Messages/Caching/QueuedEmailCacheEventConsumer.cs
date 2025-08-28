using DoJoin.Core.Domain.Messages;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Messages.Caching;

/// <summary>
/// Represents an queued email cache event consumer
/// </summary>
public partial class QueuedEmailCacheEventConsumer : CacheEventConsumer<QueuedEmail>
{
}