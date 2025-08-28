using Microsoft.AspNetCore.Mvc;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class FaviconViewComponent : DoJoinViewComponent
{
    protected readonly ICommonModelFactory _commonModelFactory;

    public FaviconViewComponent(ICommonModelFactory commonModelFactory)
    {
        _commonModelFactory = commonModelFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = await _commonModelFactory.PrepareFaviconAndAppIconsModelAsync();
        if (string.IsNullOrEmpty(model.HeadCode))
            return Content("");
        return View(model);
    }
}