using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a related product model
/// </summary>
public partial record RelatedProductModel : BaseDoJoinEntityModel
{
    #region Properties

    public int ProductId2 { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.RelatedProducts.Fields.Product")]
    public string Product2Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.RelatedProducts.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    #endregion
}