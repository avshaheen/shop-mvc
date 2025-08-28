using DoJoin.Core.Domain.Directory;
using DoJoin.Services.Caching;

namespace DoJoin.Services.Directory.Caching;

/// <summary>
/// Represents a measure dimension cache event consumer
/// </summary>
public partial class MeasureDimensionCacheEventConsumer : CacheEventConsumer<MeasureDimension>
{
}