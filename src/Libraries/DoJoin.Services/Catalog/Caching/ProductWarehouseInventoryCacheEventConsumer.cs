using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a product warehouse inventory cache event consumer
/// </summary>
public partial class ProductWarehouseInventoryCacheEventConsumer : CacheEventConsumer<ProductWarehouseInventory>
{
}