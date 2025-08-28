using Microsoft.AspNetCore.Mvc;
using DoJoin.Core.Domain.Blogs;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class BlogRssHeaderLinkViewComponent : DoJoinViewComponent
{
    protected readonly BlogSettings _blogSettings;

    public BlogRssHeaderLinkViewComponent(BlogSettings blogSettings)
    {
        _blogSettings = blogSettings;
    }

    public IViewComponentResult Invoke(int currentCategoryId, int currentProductId)
    {
        if (!_blogSettings.Enabled || !_blogSettings.ShowHeaderRssUrl)
            return Content("");

        return View();
    }
}