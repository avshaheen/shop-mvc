using DoJoin.Core.Domain.Tax;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Tax.Caching;

/// <summary>
/// Represents a TAX category cache event consumer
/// </summary>
public partial class TaxCategoryCacheEventConsumer : CacheEventConsumer<TaxCategory>
{
}