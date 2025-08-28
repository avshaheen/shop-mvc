using Microsoft.AspNetCore.Mvc;
using DoJoin.Core.Domain.Blogs;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class BlogTagsViewComponent : DoJoinViewComponent
{
    protected readonly BlogSettings _blogSettings;
    protected readonly IBlogModelFactory _blogModelFactory;

    public BlogTagsViewComponent(BlogSettings blogSettings, IBlogModelFactory blogModelFactory)
    {
        _blogSettings = blogSettings;
        _blogModelFactory = blogModelFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync(int currentCategoryId, int currentProductId)
    {
        if (!_blogSettings.Enabled)
            return Content("");

        var model = await _blogModelFactory.PrepareBlogPostTagListModelAsync();
        return View(model);
    }
}