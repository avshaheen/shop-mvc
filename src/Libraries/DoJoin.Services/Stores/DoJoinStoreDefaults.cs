using DoJoin.Core.Caching;

namespace DoJoin.Services.Stores;

/// <summary>
/// Represents default values related to stores services
/// </summary>
public static partial class DoJoinStoreDefaults
{
    #region Caching defaults

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : entity ID
    /// {1} : entity name
    /// </remarks>
    public static CacheKey StoreMappingIdsCacheKey => new("DoJoin.storemapping.ids.{0}-{1}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : entity ID
    /// {1} : entity name
    /// </remarks>
    public static CacheKey StoreMappingsCacheKey => new("DoJoin.storemapping.{0}-{1}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : entity name
    /// </remarks>
    public static CacheKey StoreMappingExistsCacheKey => new("DoJoin.storemapping.exists.{0}");

    #endregion
}