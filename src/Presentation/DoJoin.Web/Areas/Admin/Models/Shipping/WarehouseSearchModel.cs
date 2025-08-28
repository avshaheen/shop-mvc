using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Shipping;

/// <summary>
/// Represents a warehouse search model
/// </summary>
public partial record WarehouseSearchModel : BaseSearchModel
{
    [DoJoinResourceDisplayName("Admin.Orders.Shipments.List.Warehouse.SearchName")]
    public string SearchName { get; set; }
}