using DoJoin.Core.Caching;

namespace DoJoin.Web.Areas.Admin.Infrastructure.Cache;

public static partial class DoJoinModelCacheDefaults
{
    /// <summary>
    /// Key for faraPayam.com Plugins cache Defaults
    /// </summary>
    public static CacheKey WidgetZonesModelKey => new CacheKey(PrefixModelKey + "WidgetZones");

    /// <summary>
    /// Key for faraPayam.com Common Prefix
    /// </summary>
    public static string PrefixModelKey => "Fpc.Plugin.Common.";
}