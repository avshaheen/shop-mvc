using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a checkout attribute list model
/// </summary>
public partial record CheckoutAttributeListModel : BasePagedListModel<CheckoutAttributeModel>
{
}