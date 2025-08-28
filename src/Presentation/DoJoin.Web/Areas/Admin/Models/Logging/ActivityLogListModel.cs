using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Logging;

/// <summary>
/// Represents an activity log list model
/// </summary>
public partial record ActivityLogListModel : BasePagedListModel<ActivityLogModel>
{
}