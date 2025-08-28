using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Shipping;

/// <summary>
/// Represents a pickup point provider list model
/// </summary>
public partial record PickupPointProviderListModel : BasePagedListModel<PickupPointProviderModel>
{
}