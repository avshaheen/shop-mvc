using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a tier price list model
/// </summary>
public partial record TierPriceListModel : BasePagedListModel<TierPriceModel>
{
}