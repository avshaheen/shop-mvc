using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.News;

public partial record HomepageNewsItemsModel : BaseDoJoinModel
{
    public HomepageNewsItemsModel()
    {
        NewsItems = new List<NewsItemModel>();
    }

    public int WorkingLanguageId { get; set; }
    public IList<NewsItemModel> NewsItems { get; set; }
}