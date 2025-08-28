using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product list model
/// </summary>
public partial record ProductListModel : BasePagedListModel<ProductModel>
{
}