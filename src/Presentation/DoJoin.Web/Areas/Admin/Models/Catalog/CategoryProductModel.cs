using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a category product model
/// </summary>
public partial record CategoryProductModel : BaseDoJoinEntityModel
{
    #region Properties

    public int CategoryId { get; set; }

    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Categories.Products.Fields.Product")]
    public string ProductName { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Categories.Products.Fields.IsFeaturedProduct")]
    public bool IsFeaturedProduct { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Categories.Products.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    #endregion
}