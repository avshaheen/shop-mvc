using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a manufacturer product list model
/// </summary>
public partial record ManufacturerProductListModel : BasePagedListModel<ManufacturerProductModel>
{
}