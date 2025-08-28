using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a never sold products report list model
/// </summary>
public partial record NeverSoldReportListModel : BasePagedListModel<NeverSoldReportModel>
{
}