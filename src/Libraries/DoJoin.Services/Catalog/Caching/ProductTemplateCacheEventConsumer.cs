using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a product template cache event consumer
/// </summary>
public partial class ProductTemplateCacheEventConsumer : CacheEventConsumer<ProductTemplate>
{
}