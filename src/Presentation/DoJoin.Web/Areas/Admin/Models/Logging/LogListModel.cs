using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Logging;

/// <summary>
/// Represents a log list model
/// </summary>
public partial record LogListModel : BasePagedListModel<LogModel>
{
}