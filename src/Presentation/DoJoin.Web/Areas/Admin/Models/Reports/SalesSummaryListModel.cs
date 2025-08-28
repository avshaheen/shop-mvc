using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a sales summary list model
/// </summary>
public partial record SalesSummaryListModel : BasePagedListModel<SalesSummaryModel>
{
}