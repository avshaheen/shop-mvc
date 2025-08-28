using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product video list model
/// </summary>
public partial record ProductVideoListModel : BasePagedListModel<ProductVideoModel>
{
}