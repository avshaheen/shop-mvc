using DoJoin.Core.Domain.Messages;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Messages.Caching;

/// <summary>
/// Represents an email account cache event consumer
/// </summary>
public partial class EmailAccountCacheEventConsumer : CacheEventConsumer<EmailAccount>
{
}