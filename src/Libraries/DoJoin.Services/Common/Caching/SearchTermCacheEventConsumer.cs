using DoJoin.Core.Domain.Common;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Common.Caching;

/// <summary>
/// Represents a search term cache event consumer
/// </summary>
public partial class SearchTermCacheEventConsumer : CacheEventConsumer<SearchTerm>
{
}