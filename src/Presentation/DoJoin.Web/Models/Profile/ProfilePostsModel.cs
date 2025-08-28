using DoJoin.Web.Framework.Models;
using DoJoin.Web.Models.Common;

namespace DoJoin.Web.Models.Profile;

public partial record ProfilePostsModel : BaseDoJoinModel
{
    public IList<PostsModel> Posts { get; set; }
    public PagerModel PagerModel { get; set; }
}