using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product warehouse inventory model
/// </summary>
public partial record ProductWarehouseInventoryModel : BaseDoJoinModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductWarehouseInventory.Fields.Warehouse")]
    public int WarehouseId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductWarehouseInventory.Fields.Warehouse")]
    public string WarehouseName { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductWarehouseInventory.Fields.WarehouseUsed")]
    public bool WarehouseUsed { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductWarehouseInventory.Fields.StockQuantity")]
    public int StockQuantity { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductWarehouseInventory.Fields.ReservedQuantity")]
    public int ReservedQuantity { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.ProductWarehouseInventory.Fields.PlannedQuantity")]
    public int PlannedQuantity { get; set; }

    #endregion
}