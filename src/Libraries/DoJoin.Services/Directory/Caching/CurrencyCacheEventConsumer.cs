using DoJoin.Core.Domain.Directory;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Directory.Caching;

/// <summary>
/// Represents a currency cache event consumer
/// </summary>
public partial class CurrencyCacheEventConsumer : CacheEventConsumer<Currency>
{
}