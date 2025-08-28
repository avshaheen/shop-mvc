using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.News;

public partial record AddNewsCommentModel : BaseDoJoinModel
{
    [DoJoinResourceDisplayName("News.Comments.CommentTitle")]
    public string CommentTitle { get; set; }

    [DoJoinResourceDisplayName("News.Comments.CommentText")]
    public string CommentText { get; set; }

    public bool DisplayCaptcha { get; set; }
}