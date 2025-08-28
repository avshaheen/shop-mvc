using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a registered customers report list model
/// </summary>
public partial record RegisteredCustomersReportListModel : BasePagedListModel<RegisteredCustomersReportModel>
{
}