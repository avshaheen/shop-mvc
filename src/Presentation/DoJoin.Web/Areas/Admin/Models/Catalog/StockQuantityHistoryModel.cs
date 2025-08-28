using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a stock quantity history model
/// </summary>
public partial record StockQuantityHistoryModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Catalog.Products.StockQuantityHistory.Fields.Warehouse")]
    public string WarehouseName { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.StockQuantityHistory.Fields.Combination")]
    public string AttributeCombination { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.StockQuantityHistory.Fields.QuantityAdjustment")]
    public int QuantityAdjustment { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.StockQuantityHistory.Fields.StockQuantity")]
    public int StockQuantity { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.StockQuantityHistory.Fields.Message")]
    public string Message { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.StockQuantityHistory.Fields.CreatedOn")]
    [UIHint("DecimalNullable")]
    public DateTime CreatedOn { get; set; }

    #endregion
}