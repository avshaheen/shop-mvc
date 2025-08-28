using DoJoin.Core.Caching;

namespace DoJoin.Web.Areas.Admin.Infrastructure.Cache;

public static partial class DoJoinModelCacheDefaults
{
    /// <summary>
    /// Key for dojoinWeb.com news cache
    /// </summary>
    public static CacheKey OfficialNewsModelKey => new("DoJoin.pres.admin.official.news");

    /// <summary>
    /// Key for categories caching
    /// </summary>
    public static CacheKey CategoriesListKey => new("DoJoin.pres.admin.categories.list");

    /// <summary>
    /// Key for manufacturers caching
    /// </summary>
    public static CacheKey ManufacturersListKey => new("DoJoin.pres.admin.manufacturers.list");

    /// <summary>
    /// Key for vendors caching
    /// </summary>
    public static CacheKey VendorsListKey => new("DoJoin.pres.admin.vendors.list");
}