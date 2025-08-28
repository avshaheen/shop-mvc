using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Shipping;

/// <summary>
/// Represents a warehouse list model
/// </summary>
public partial record WarehouseListModel : BasePagedListModel<WarehouseModel>
{
}