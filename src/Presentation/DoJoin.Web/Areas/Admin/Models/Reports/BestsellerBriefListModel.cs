using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a bestseller brief list model
/// </summary>
public partial record BestsellerBriefListModel : BasePagedListModel<BestsellerModel>
{
}