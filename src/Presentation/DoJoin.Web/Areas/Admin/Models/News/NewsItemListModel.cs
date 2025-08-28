using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.News;

/// <summary>
/// Represents a news item list model
/// </summary>
public partial record NewsItemListModel : BasePagedListModel<NewsItemModel>
{
}