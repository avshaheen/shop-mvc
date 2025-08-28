using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a stock quantity history search model
/// </summary>
public partial record StockQuantityHistorySearchModel : BaseSearchModel
{
    #region Ctor

    public StockQuantityHistorySearchModel()
    {
        AvailableWarehouses = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.List.SearchWarehouse")]
    public int WarehouseId { get; set; }

    public IList<SelectListItem> AvailableWarehouses { get; set; }

    #endregion
}