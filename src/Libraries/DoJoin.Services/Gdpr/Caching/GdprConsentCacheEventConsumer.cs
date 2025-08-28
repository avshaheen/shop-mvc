using DoJoin.Core.Domain.Gdpr;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Gdpr.Caching;

/// <summary>
/// Represents a GDPR consent cache event consumer
/// </summary>
public partial class GdprConsentCacheEventConsumer : CacheEventConsumer<GdprConsent>
{
}