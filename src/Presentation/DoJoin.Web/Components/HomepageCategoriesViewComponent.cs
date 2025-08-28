using Microsoft.AspNetCore.Mvc;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class HomepageCategoriesViewComponent : DoJoinViewComponent
{
    protected readonly ICatalogModelFactory _catalogModelFactory;

    public HomepageCategoriesViewComponent(ICatalogModelFactory catalogModelFactory)
    {
        _catalogModelFactory = catalogModelFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = await _catalogModelFactory.PrepareHomepageCategoryModelsAsync();
        if (!model.Any())
            return Content("");

        return View(model);
    }
}