using DoJoin.Web.Areas.Admin.Models.ShoppingCart;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Customers;

/// <summary>
/// Represents a customer shopping cart list model
/// </summary>
public partial record CustomerShoppingCartListModel : BasePagedListModel<ShoppingCartItemModel>
{
}