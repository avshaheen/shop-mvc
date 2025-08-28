using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Blogs;

/// <summary>
/// Represents a blog content model
/// </summary>
public partial record BlogContentModel : BaseDoJoinModel
{
    #region Ctor

    public BlogContentModel()
    {
        BlogPosts = new BlogPostSearchModel();
        BlogComments = new BlogCommentSearchModel();
        SearchTitle = new BlogPostSearchModel().SearchTitle;
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.List.SearchTitle")]
    public string SearchTitle { get; set; }

    public BlogPostSearchModel BlogPosts { get; set; }

    public BlogCommentSearchModel BlogComments { get; set; }

    #endregion
}