using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.News;

public partial record NewsItemListModel : BaseDoJoinModel
{
    public NewsItemListModel()
    {
        PagingFilteringContext = new NewsPagingFilteringModel();
        NewsItems = new List<NewsItemModel>();
    }

    public int WorkingLanguageId { get; set; }
    public NewsPagingFilteringModel PagingFilteringContext { get; set; }
    public IList<NewsItemModel> NewsItems { get; set; }
}