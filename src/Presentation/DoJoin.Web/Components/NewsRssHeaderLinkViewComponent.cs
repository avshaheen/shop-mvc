using Microsoft.AspNetCore.Mvc;
using DoJoin.Core.Domain.News;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class NewsRssHeaderLinkViewComponent : DoJoinViewComponent
{
    protected readonly NewsSettings _newsSettings;

    public NewsRssHeaderLinkViewComponent(NewsSettings newsSettings)
    {
        _newsSettings = newsSettings;
    }

    public IViewComponentResult Invoke(int currentCategoryId, int currentProductId)
    {
        if (!_newsSettings.Enabled || !_newsSettings.ShowHeaderRssUrl)
            return Content("");

        return View();
    }
}