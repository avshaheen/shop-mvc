using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.News;

/// <summary>
/// Represents a news content model
/// </summary>
public partial record NewsContentModel : BaseDoJoinModel
{
    #region Ctor

    public NewsContentModel()
    {
        NewsItems = new NewsItemSearchModel();
        NewsComments = new NewsCommentSearchModel();
        SearchTitle = new NewsItemSearchModel().SearchTitle;
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.ContentManagement.News.NewsItems.List.SearchTitle")]
    public string SearchTitle { get; set; }

    public NewsItemSearchModel NewsItems { get; set; }

    public NewsCommentSearchModel NewsComments { get; set; }

    #endregion
}