using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Localization;

namespace DoJoin.Services.Localization;

/// <summary>
/// Represents default values related to localization services
/// </summary>
public static partial class DoJoinLocalizationDefaults
{
    #region Locales

    /// <summary>
    /// Gets a prefix of locale resources for the admin area
    /// </summary>
    public static string AdminLocaleStringResourcesPrefix => "Admin.";

    /// <summary>
    /// Gets a prefix of locale resources for enumerations 
    /// </summary>
    public static string EnumLocaleStringResourcesPrefix => "Enums.";

    /// <summary>
    /// Gets a prefix of locale resources for permissions 
    /// </summary>
    public static string PermissionLocaleStringResourcesPrefix => "Permission.";

    /// <summary>
    /// Gets a prefix of locale resources for plugin friendly names 
    /// </summary>
    public static string PluginNameLocaleStringResourcesPrefix => "Plugins.FriendlyName.";

    #endregion

    #region Caching defaults

    #region Languages

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : store ID
    /// {1} : show hidden records?
    /// </remarks>
    public static CacheKey LanguagesAllCacheKey => new("DoJoin.language.all.{0}-{1}", LanguagesByStorePrefix, DoJoinEntityCacheDefaults<Language>.AllPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : store ID
    /// </remarks>
    public static string LanguagesByStorePrefix => "DoJoin.language.all.{0}";

    #endregion

    #region Locales

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// </remarks>
    public static CacheKey LocaleStringResourcesAllPublicCacheKey => new("DoJoin.localestringresource.bylanguage.public.{0}", DoJoinEntityCacheDefaults<LocaleStringResource>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// </remarks>
    public static CacheKey LocaleStringResourcesAllAdminCacheKey => new("DoJoin.localestringresource.bylanguage.admin.{0}", DoJoinEntityCacheDefaults<LocaleStringResource>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// </remarks>
    public static CacheKey LocaleStringResourcesAllCacheKey => new("DoJoin.localestringresource.bylanguage.{0}", DoJoinEntityCacheDefaults<LocaleStringResource>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// {1} : resource key
    /// </remarks>
    public static CacheKey LocaleStringResourcesByNameCacheKey => new("DoJoin.localestringresource.byname.{0}-{1}", LocaleStringResourcesByNamePrefix, DoJoinEntityCacheDefaults<LocaleStringResource>.Prefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// </remarks>
    public static string LocaleStringResourcesByNamePrefix => "DoJoin.localestringresource.byname.{0}";

    #endregion

    #region Localized properties

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// {1} : entity ID
    /// {2} : locale key group
    /// {3} : locale key
    /// </remarks>
    public static CacheKey LocalizedPropertyCacheKey => new("DoJoin.localizedproperty.value.{0}-{1}-{2}-{3}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : entity ID
    /// {1} : locale key group
    /// {2} : locale key
    /// </remarks>
    public static CacheKey LocalizedPropertiesCacheKey => new("DoJoin.localizedproperty.all.{0}-{1}-{2}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// </remarks>
    public static CacheKey LocalizedPropertyLookupCacheKey => new("DoJoin.localizedproperty.value.{0}");

    #endregion

    #endregion
}