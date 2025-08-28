using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Blogs;

public partial record BlogPostTagModel : BaseDoJoinModel
{
    public string Name { get; set; }

    public int BlogPostCount { get; set; }
}