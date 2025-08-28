using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a cross-sell product list model
/// </summary>
public partial record CrossSellProductListModel : BasePagedListModel<CrossSellProductModel>
{
}