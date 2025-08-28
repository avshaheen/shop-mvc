using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.ShoppingCart;

/// <summary>
/// Represents a shopping cart item list model
/// </summary>
public partial record ShoppingCartItemListModel : BasePagedListModel<ShoppingCartItemModel>
{
}