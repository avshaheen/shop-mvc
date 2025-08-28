using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Forums;

/// <summary>
/// Represents a forum group list model
/// </summary>
public partial record ForumGroupListModel : BasePagedListModel<ForumGroupModel>
{
}