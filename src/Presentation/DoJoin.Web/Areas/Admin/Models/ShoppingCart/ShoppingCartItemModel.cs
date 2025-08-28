using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.ShoppingCart;

/// <summary>
/// Represents a shopping cart item model
/// </summary>
public partial record ShoppingCartItemModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.CurrentCarts.Store")]
    public string Store { get; set; }

    [DoJoinResourceDisplayName("Admin.CurrentCarts.Product")]
    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.CurrentCarts.Product")]
    public string ProductName { get; set; }

    public string AttributeInfo { get; set; }

    [DoJoinResourceDisplayName("Admin.CurrentCarts.UnitPrice")]
    public string UnitPrice { get; set; }
    public decimal UnitPriceValue { get; set; }

    [DoJoinResourceDisplayName("Admin.CurrentCarts.Quantity")]
    public int Quantity { get; set; }

    [DoJoinResourceDisplayName("Admin.CurrentCarts.Total")]
    public string Total { get; set; }
    public decimal TotalValue { get; set; }

    [DoJoinResourceDisplayName("Admin.CurrentCarts.UpdatedOn")]
    public DateTime UpdatedOn { get; set; }

    #endregion
}