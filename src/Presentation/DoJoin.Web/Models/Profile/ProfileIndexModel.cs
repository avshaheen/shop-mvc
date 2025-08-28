using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Profile;

public partial record ProfileIndexModel : BaseDoJoinModel
{
    public int CustomerProfileId { get; set; }
    public string ProfileTitle { get; set; }
    public int PostsPage { get; set; }
    public bool PagingPosts { get; set; }
    public bool ForumsEnabled { get; set; }
}