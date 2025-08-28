using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a product picture mapping cache event consumer
/// </summary>
public partial class ProductPictureCacheEventConsumer : CacheEventConsumer<ProductPicture>
{
}