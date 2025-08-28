using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.News;

/// <summary>
/// Represents a news item model
/// </summary>
public partial record NewsItemModel : BaseDoJoinEntityModel, IStoreMappingSupportedModel
{
    #region Ctor

    public NewsItemModel()
    {
        AvailableLanguages = new List<SelectListItem>();

        SelectedStoreIds = new List<int>();
        AvailableStores = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.Language")]
    public int LanguageId { get; set; }

    public IList<SelectListItem> AvailableLanguages { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.Language")]
    public string LanguageName { get; set; }

    //store mapping
    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.LimitedToStores")]
    public IList<int> SelectedStoreIds { get; set; }

    public IList<SelectListItem> AvailableStores { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.Title")]
    public string Title { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.Short")]
    public string Short { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.Full")]
    public string Full { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.AllowComments")]
    public bool AllowComments { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.StartDate")]
    [UIHint("DateTimeNullable")]
    public DateTime? StartDateUtc { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.EndDate")]
    [UIHint("DateTimeNullable")]
    public DateTime? EndDateUtc { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.MetaKeywords")]
    public string MetaKeywords { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.MetaDescription")]
    public string MetaDescription { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.MetaTitle")]
    public string MetaTitle { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.SeName")]
    public string SeName { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.Published")]
    public bool Published { get; set; }

    public int ApprovedComments { get; set; }

    public int NotApprovedComments { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.Fields.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    #endregion
}