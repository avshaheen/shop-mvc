using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a related product list model
/// </summary>
public partial record RelatedProductListModel : BasePagedListModel<RelatedProductModel>
{
}