using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.News;

public partial record NewsCommentModel : BaseDoJoinEntityModel
{
    public int CustomerId { get; set; }

    public string CustomerName { get; set; }

    public string CustomerAvatarUrl { get; set; }

    public string CommentTitle { get; set; }

    public string CommentText { get; set; }

    public DateTime CreatedOn { get; set; }

    public bool AllowViewingProfiles { get; set; }
}