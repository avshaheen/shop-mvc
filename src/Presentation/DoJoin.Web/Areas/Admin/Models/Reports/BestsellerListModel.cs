using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Reports;

/// <summary>
/// Represents a bestseller list model
/// </summary>
public partial record BestsellerListModel : BasePagedListModel<BestsellerModel>
{
}