using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Shipping;

namespace DoJoin.Services.Shipping;

/// <summary>
/// Represents default values related to shipping services
/// </summary>
public static partial class DoJoinShippingDefaults
{
    #region Caching defaults

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : country identifier
    /// </remarks>
    public static CacheKey ShippingMethodsAllCacheKey => new("DoJoin.shippingmethod.all.{0}", DoJoinEntityCacheDefaults<ShippingMethod>.AllPrefix);

    #endregion
}