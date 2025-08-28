using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a low stock product model
/// </summary>
public partial record LowStockProductModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Fields.Name")]
    public string Name { get; set; }

    public string Attributes { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Fields.ManageInventoryMethod")]
    public string ManageInventoryMethod { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Fields.StockQuantity")]
    public int StockQuantity { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.Fields.Published")]
    public bool Published { get; set; }

    #endregion
}