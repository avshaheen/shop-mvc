using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Blogs;

/// <summary>
/// Represents a blog post list model
/// </summary>
public partial record BlogPostListModel : BasePagedListModel<BlogPostModel>
{
}