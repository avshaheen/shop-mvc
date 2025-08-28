using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a cross-sell product cache event consumer
/// </summary>
public partial class CrossSellProductCacheEventConsumer : CacheEventConsumer<CrossSellProduct>
{
}