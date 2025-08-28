using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Blogs;

public partial record AddBlogCommentModel : BaseDoJoinEntityModel
{
    [DoJoinResourceDisplayName("Blog.Comments.CommentText")]
    public string CommentText { get; set; }

    public bool DisplayCaptcha { get; set; }
}