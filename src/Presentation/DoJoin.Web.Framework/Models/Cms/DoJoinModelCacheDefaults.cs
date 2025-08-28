using DoJoin.Core.Caching;

namespace DoJoin.Web.Framework.Models.Cms;

public static partial class WidgetModelDefaults
{
    /// <summary>
    /// Key for widget info
    /// </summary>
    /// <remarks>
    /// {0} : current customer role IDs hash
    /// {1} : current store ID
    /// {2} : widget zone
    /// {3} : current theme name
    /// </remarks>
    public static CacheKey WidgetModelKey => new("DoJoin.pres.widget-{0}-{1}-{2}-{3}", WidgetPrefixCacheKey);
    public static string WidgetPrefixCacheKey => "DoJoin.pres.widget";
}