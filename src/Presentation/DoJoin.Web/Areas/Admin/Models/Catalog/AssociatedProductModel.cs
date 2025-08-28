using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents an associated product model
/// </summary>
public partial record AssociatedProductModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Catalog.Products.AssociatedProducts.Fields.Product")]
    public string ProductName { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.AssociatedProducts.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    #endregion
}