using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a model of products that use the product attribute
/// </summary>
public partial record ProductAttributeProductModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.ProductAttributes.UsedByProducts.Product")]
    public string ProductName { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.ProductAttributes.UsedByProducts.Published")]
    public bool Published { get; set; }

    #endregion
}