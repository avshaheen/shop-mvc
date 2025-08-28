using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Polls;

/// <summary>
/// Represents a poll list model
/// </summary>
public partial record PollListModel : BasePagedListModel<PollModel>
{
}