using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.News;

/// <summary>
/// Represents a news comment model
/// </summary>
public partial record NewsCommentModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.Comments.Fields.NewsItem")]
    public int NewsItemId { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.Comments.Fields.NewsItem")]
    public string NewsItemTitle { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.Comments.Fields.Customer")]
    public int CustomerId { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.Comments.Fields.Customer")]
    public string CustomerInfo { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.Comments.Fields.CommentTitle")]
    public string CommentTitle { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.Comments.Fields.CommentText")]
    public string CommentText { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.Comments.Fields.IsApproved")]
    public bool IsApproved { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.Comments.Fields.StoreName")]
    public int StoreId { get; set; }

    public string StoreName { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.Comments.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    #endregion
}