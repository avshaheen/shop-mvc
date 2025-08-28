using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Blogs;

/// <summary>
/// Represents a blog post model
/// </summary>
public partial record BlogPostModel : BaseDoJoinEntityModel, IStoreMappingSupportedModel
{
    #region Ctor

    public BlogPostModel()
    {
        AvailableLanguages = new List<SelectListItem>();
        SelectedStoreIds = new List<int>();
        AvailableStores = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.Language")]
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.IncludeInSitemap")]
    public bool IncludeInSitemap { get; set; }

    public IList<SelectListItem> AvailableLanguages { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.Language")]
    public string LanguageName { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.Title")]
    public string Title { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.Body")]
    public string Body { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.BodyOverview")]
    public string BodyOverview { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.AllowComments")]
    public bool AllowComments { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.Tags")]
    public string Tags { get; set; }

    public string InitialBlogTags { get; set; }

    public int ApprovedComments { get; set; }

    public int NotApprovedComments { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.StartDate")]
    [UIHint("DateTimeNullable")]
    public DateTime? StartDateUtc { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.EndDate")]
    [UIHint("DateTimeNullable")]
    public DateTime? EndDateUtc { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.MetaKeywords")]
    public string MetaKeywords { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.MetaDescription")]
    public string MetaDescription { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.MetaTitle")]
    public string MetaTitle { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.SeName")]
    public string SeName { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    //store mapping
    [DoJoinResourceDisplayName("Admin.ContentManagement.Blog.BlogPosts.Fields.LimitedToStores")]
    public IList<int> SelectedStoreIds { get; set; }
    public IList<SelectListItem> AvailableStores { get; set; }

    #endregion
}