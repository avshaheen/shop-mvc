using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a manufacturer list model
/// </summary>
public partial record ManufacturerListModel : BasePagedListModel<ManufacturerModel>
{
}