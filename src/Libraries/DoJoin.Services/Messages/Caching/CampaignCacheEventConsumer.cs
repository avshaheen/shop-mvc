using DoJoin.Core.Domain.Messages;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Messages.Caching;

/// <summary>
/// Represents a campaign cache event consumer
/// </summary>
public partial class CampaignCacheEventConsumer : CacheEventConsumer<Campaign>
{
}