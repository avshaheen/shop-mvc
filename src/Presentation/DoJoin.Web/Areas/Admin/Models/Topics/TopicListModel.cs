using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Topics;

/// <summary>
/// Represents a topic list model
/// </summary>
public partial record TopicListModel : BasePagedListModel<TopicModel>
{
}