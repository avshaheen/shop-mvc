using DoJoin.Web.Areas.Admin.Models.Catalog;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a product list model to add to the order
/// </summary>
public partial record AddProductToOrderListModel : BasePagedListModel<ProductModel>
{
}