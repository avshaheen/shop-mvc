using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Plugin.Widgets.BlackFridaySpinner.Components;

public class WidgetsBlackFridaySpinnerViewComponent : DoJoinViewComponent
{

    public WidgetsBlackFridaySpinnerViewComponent()
    {}

    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task<IViewComponentResult> InvokeAsync(string widgetZone)
    {
        return View("~/Plugins/Widgets.BlackFridaySpinner/Views/PublicInfo.cshtml");
    }

}