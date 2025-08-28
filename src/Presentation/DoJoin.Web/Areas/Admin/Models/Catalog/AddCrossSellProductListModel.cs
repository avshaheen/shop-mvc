using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a cross-sell product list model to add to the product
/// </summary>
public partial record AddCrossSellProductListModel : BasePagedListModel<ProductModel>
{
}