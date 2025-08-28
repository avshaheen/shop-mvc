using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Profile;

public partial record PostsModel : BaseDoJoinModel
{
    public int ForumTopicId { get; set; }
    public string ForumTopicTitle { get; set; }
    public string ForumTopicSlug { get; set; }
    public string ForumPostText { get; set; }
    public string Posted { get; set; }
}