using DoJoin.Core.Domain.Forums;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Forums.Caching;

/// <summary>
/// Represents a private message cache event consumer
/// </summary>
public partial class PrivateMessageCacheEventConsumer : CacheEventConsumer<PrivateMessage>
{
}