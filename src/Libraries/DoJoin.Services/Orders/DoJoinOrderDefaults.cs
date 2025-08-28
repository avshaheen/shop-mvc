using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Orders;

namespace DoJoin.Services.Orders;

/// <summary>
/// Represents default values related to orders services
/// </summary>
public static partial class DoJoinOrderDefaults
{
    #region Caching defaults

    #region Checkout attributes

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : store ID
    /// {1} : A value indicating whether we should exclude shippable attributes
    /// </remarks>
    public static CacheKey CheckoutAttributesAllCacheKey => new("DoJoin.checkoutattribute.all.{0}-{1}", DoJoinEntityCacheDefaults<CheckoutAttribute>.AllPrefix);

    #endregion

    #region ShoppingCart

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : customer ID
    /// {1} : shopping cart type
    /// {2} : store ID
    /// {3} : product ID
    /// {4} : created from date
    /// {5} : created to date
    /// </remarks>
    public static CacheKey ShoppingCartItemsAllCacheKey => new("DoJoin.shoppingcartitem.all.{0}-{1}-{2}-{3}-{4}-{5}", ShoppingCartItemsByCustomerPrefix, DoJoinEntityCacheDefaults<ShoppingCartItem>.AllPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : customer identifier
    /// </remarks>
    public static string ShoppingCartItemsByCustomerPrefix => "DoJoin.shoppingcartitem.all.{0}";


    #endregion

    #endregion
}