using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a category list model
/// </summary>
public partial record CategoryListModel : BasePagedListModel<CategoryModel>
{
}