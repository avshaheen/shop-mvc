using Microsoft.AspNetCore.Mvc;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class SocialButtonsViewComponent : DoJoinViewComponent
{
    protected readonly ICommonModelFactory _commonModelFactory;

    public SocialButtonsViewComponent(ICommonModelFactory commonModelFactory)
    {
        _commonModelFactory = commonModelFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = await _commonModelFactory.PrepareSocialModelAsync();
        return View(model);
    }
}