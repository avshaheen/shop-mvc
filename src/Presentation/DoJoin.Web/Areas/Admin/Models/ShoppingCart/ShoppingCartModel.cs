using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.ShoppingCart;

/// <summary>
/// Represents a shopping cart model
/// </summary>
public partial record ShoppingCartModel : BaseDoJoinModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.CurrentCarts.Customer")]
    public int CustomerId { get; set; }

    [DoJoinResourceDisplayName("Admin.CurrentCarts.Customer")]
    public string CustomerEmail { get; set; }

    [DoJoinResourceDisplayName("Admin.CurrentCarts.TotalItems")]
    public int TotalItems { get; set; }

    #endregion
}