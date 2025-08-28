using DoJoin.Core.Caching;


namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Infrastructure.Cache
{
    /// <summary>
    /// Represents default values related to directory services
    /// </summary>
    public static partial class CacheDefaults
    {
        #region Caching defaults
        /// <summary>
        /// Gets a key for caching
        /// </summary>
        public static CacheKey MarkerLimitationListKey => new CacheKey("DoJoin.AddressLocationMarker.List", MarkerLimitationPrefix);

        /// <summary>
        /// Gets a key pattern to clear cache
        /// </summary>
        public static string MarkerLimitationPrefix => "DoJoin.AddressLocationMarker";   
        /// <summary>
        /// Gets a key for caching
        /// </summary>
        public static CacheKey MarkerLimitationPointListKey => new CacheKey("DoJoin.AddressLocationMarker.Points.{0}", MarkerLimitationPrefix);



        #endregion

    }
}