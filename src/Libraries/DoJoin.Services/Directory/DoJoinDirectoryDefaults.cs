using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Directory;

namespace DoJoin.Services.Directory;

/// <summary>
/// Represents default values related to directory services
/// </summary>
public static partial class DoJoinDirectoryDefaults
{
    #region Caching defaults

    #region Countries

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : Two letter ISO code
    /// </remarks>
    public static CacheKey CountriesByTwoLetterCodeCacheKey => new("DoJoin.country.bytwoletter.{0}", DoJoinEntityCacheDefaults<Country>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : Two letter ISO code
    /// </remarks>
    public static CacheKey CountriesByThreeLetterCodeCacheKey => new("DoJoin.country.bythreeletter.{0}", DoJoinEntityCacheDefaults<Country>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// {1} : show hidden records?
    /// {2} : current store ID
    /// </remarks>
    public static CacheKey CountriesAllCacheKey => new("DoJoin.country.all.{0}-{1}-{2}", DoJoinEntityCacheDefaults<Country>.Prefix);

    #endregion

    #region Currencies

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : show hidden records?
    /// </remarks>
    public static CacheKey CurrenciesAllCacheKey => new("DoJoin.currency.all.{0}", DoJoinEntityCacheDefaults<Currency>.AllPrefix);

    #endregion

    #region States and provinces

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : country ID
    /// {1} : language ID
    /// {2} : show hidden records?
    /// </remarks>
    public static CacheKey StateProvincesByCountryCacheKey => new("DoJoin.stateprovince.bycountry.{0}-{1}-{2}", DoJoinEntityCacheDefaults<StateProvince>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : show hidden records?
    /// </remarks>
    public static CacheKey StateProvincesAllCacheKey => new("DoJoin.stateprovince.all.{0}", DoJoinEntityCacheDefaults<StateProvince>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : abbreviation
    /// {1} : country ID
    /// </remarks>
    public static CacheKey StateProvincesByAbbreviationCacheKey => new("DoJoin.stateprovince.byabbreviation.{0}-{1}", DoJoinEntityCacheDefaults<StateProvince>.Prefix);

    #endregion

    #endregion
}