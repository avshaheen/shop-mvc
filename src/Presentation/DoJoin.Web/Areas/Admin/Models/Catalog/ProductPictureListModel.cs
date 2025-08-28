using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product picture list model
/// </summary>
public partial record ProductPictureListModel : BasePagedListModel<ProductPictureModel>
{
}