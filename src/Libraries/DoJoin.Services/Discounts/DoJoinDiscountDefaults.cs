using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Discounts;

namespace DoJoin.Services.Discounts;

/// <summary>
/// Represents default values related to discounts services
/// </summary>
public static partial class DoJoinDiscountDefaults
{
    /// <summary>
    /// Gets the query parameter name to retrieve discount coupon code from URL
    /// </summary>
    public static string DiscountCouponQueryParameter => "discountcoupon";

    #region Caching defaults

    /// <summary>
    /// Key for discount requirement of a certain discount
    /// </summary>
    /// <remarks>
    /// {0} : discount id
    /// </remarks>
    public static CacheKey DiscountRequirementsByDiscountCacheKey => new("DoJoin.discountrequirement.bydiscount.{0}");

    /// <summary>
    /// Key for caching
    /// </summary>
    /// <remarks>
    /// {0} : parent id
    /// </remarks>
    public static CacheKey DiscountRequirementsByParentCacheKey => new("DoJoin.discountrequirement.byparent.{0}");

    /// <summary>
    /// Key for caching
    /// </summary>
    /// <remarks>
    /// {0} : show hidden records?
    /// {1} : coupon code
    /// {2} : discount name
    /// {3} : is active
    /// </remarks>
    public static CacheKey DiscountAllCacheKey => new("DoJoin.discount.all.{0}-{1}-{2}-{3}", DoJoinEntityCacheDefaults<Discount>.AllPrefix);

    /// <summary>
    /// Key for caching
    /// </summary>
    /// <remarks>
    /// {0} - entity type
    /// {1} - entity id
    /// </remarks>
    public static CacheKey AppliedDiscountsCacheKey => new("DoJoin.discount.applied.{0}-{1}", AppliedDiscountsCachePrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string AppliedDiscountsCachePrefix => "DoJoin.discount.applied.";

    /// <summary>
    /// Key for category IDs of a discount
    /// </summary>
    /// <remarks>
    /// {0} : discount id
    /// {1} : roles of the current user
    /// {2} : current store ID
    /// </remarks>
    public static CacheKey CategoryIdsByDiscountCacheKey => new("DoJoin.discount.categoryids.bydiscount.{0}-{1}-{2}", CategoryIdsByDiscountPrefix, CategoryIdsPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : discount id
    /// </remarks>
    public static string CategoryIdsByDiscountPrefix => "DoJoin.discount.categoryids.bydiscount.{0}";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string CategoryIdsPrefix => "DoJoin.discount.categoryids.bydiscount.";

    /// <summary>
    /// Key for manufacturer IDs of a discount
    /// </summary>
    /// <remarks>
    /// {0} : discount id
    /// {1} : roles of the current user
    /// {2} : current store ID
    /// </remarks>
    public static CacheKey ManufacturerIdsByDiscountCacheKey => new("DoJoin.discount.manufacturerids.bydiscount.{0}-{1}-{2}", ManufacturerIdsByDiscountPrefix, ManufacturerIdsPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : discount id
    /// </remarks>
    public static string ManufacturerIdsByDiscountPrefix => "DoJoin.discount.manufacturerids.bydiscount.{0}";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ManufacturerIdsPrefix => "DoJoin.discount.manufacturerids.bydiscount.";

    #endregion
}