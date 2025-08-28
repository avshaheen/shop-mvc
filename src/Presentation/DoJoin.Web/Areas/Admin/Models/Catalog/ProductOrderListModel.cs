using DoJoin.Web.Areas.Admin.Models.Orders;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product order list model
/// </summary>
public partial record ProductOrderListModel : BasePagedListModel<OrderModel>
{
}