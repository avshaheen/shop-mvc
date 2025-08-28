using DoJoin.Core.Domain.Messages;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Messages.Caching;

/// <summary>
/// Represents news letter subscription cache event consumer
/// </summary>
public partial class NewsLetterSubscriptionCacheEventConsumer : CacheEventConsumer<NewsLetterSubscription>
{
}