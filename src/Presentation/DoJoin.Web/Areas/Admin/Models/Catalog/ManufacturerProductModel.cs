using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a manufacturer product model
/// </summary>
public partial record ManufacturerProductModel : BaseDoJoinEntityModel
{
    #region Properties

    public int ManufacturerId { get; set; }

    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Manufacturers.Products.Fields.Product")]
    public string ProductName { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Manufacturers.Products.Fields.IsFeaturedProduct")]
    public bool IsFeaturedProduct { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Manufacturers.Products.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    #endregion
}