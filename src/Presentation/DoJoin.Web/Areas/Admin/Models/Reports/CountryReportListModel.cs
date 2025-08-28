using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a country report list model
/// </summary>
public partial record CountryReportListModel : BasePagedListModel<CountryReportModel>
{
}