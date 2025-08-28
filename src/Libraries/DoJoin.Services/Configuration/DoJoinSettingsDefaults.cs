using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Configuration;

namespace DoJoin.Services.Configuration;

/// <summary>
/// Represents default values related to settings
/// </summary>
public static partial class DoJoinSettingsDefaults
{
    #region Caching defaults

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    public static CacheKey SettingsAllAsDictionaryCacheKey => new("DoJoin.setting.all.dictionary.", DoJoinEntityCacheDefaults<Setting>.Prefix);

    #endregion
}