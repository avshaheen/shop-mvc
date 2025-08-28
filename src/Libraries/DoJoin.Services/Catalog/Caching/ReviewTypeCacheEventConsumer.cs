using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a review type cache event consumer
/// </summary>
public partial class ReviewTypeCacheEventConsumer : CacheEventConsumer<ReviewType>
{
}