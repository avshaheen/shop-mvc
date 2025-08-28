using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a shipment list model
/// </summary>
public partial record ShipmentListModel : BasePagedListModel<ShipmentModel>
{
}