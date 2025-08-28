using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a list model of products that use the product attribute
/// </summary>
public partial record ProductAttributeProductListModel : BasePagedListModel<ProductAttributeProductModel>
{
}