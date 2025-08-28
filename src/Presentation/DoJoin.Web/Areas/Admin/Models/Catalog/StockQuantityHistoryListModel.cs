using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a stock quantity history list model
/// </summary>
public partial record StockQuantityHistoryListModel : BasePagedListModel<StockQuantityHistoryModel>
{
}