using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a checkout attribute value list model
/// </summary>
public partial record CheckoutAttributeValueListModel : BasePagedListModel<CheckoutAttributeValueModel>
{
}