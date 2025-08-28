using DoJoin.Core.Caching;
using DoJoin.Plugin.Widgets.AllInOne.Domain;


namespace DoJoin.Plugin.Widgets.AllInOne.Infrastructure.Cache
{
    /// <summary>
    /// Represents default values related to directory services
    /// </summary>
    public static partial class CacheDefaults
    {
        #region Caching defaults
            /// <summary>
            /// Key for caching all records
            /// </summary>
            public static CacheKey ALLINONESBYWidgetZones => new CacheKey("DoJoin.allinone.bywidgetzones-{0}", AllInOnePrefixCacheKey, ALLINONES_BY_Id);
            public static string ALLINONES_BY_Id => "DoJoin.allinone.bywidgetzones-{0}-";
            public static string AllInOnePrefixCacheKey => "DoJoin.allinone";

        /// <summary>
        /// Key for AllInOne picture caching
        /// </summary>
        /// <remarks>
        /// {0} : AllInOneItem id
        /// {1} : picture size
        /// {2} : value indicating whether a default picture is displayed in case if no real picture exists
        /// {3} : language ID ("alt" and "title" can depend on localized category name)
        /// {4} : is connection SSL secured?
        /// {5} : current store ID
        /// </remarks>
        public static CacheKey AllInOnePictureModelKey => new CacheKey("DoJoin.allinone.picture-{0}-{1}-{2}-{3}-{4}-{5}", AllInOnePicturePrefixCacheKey, CategoryPicturePrefixCacheKeyById);
            public static string AllInOnePicturePrefixCacheKey => "DoJoin.allinone.picture";
            public static string CategoryPicturePrefixCacheKeyById => "DoJoin.allinone.picture-{0}-";
        #endregion

    }
}