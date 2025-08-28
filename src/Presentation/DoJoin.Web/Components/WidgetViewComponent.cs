using Microsoft.AspNetCore.Mvc;
using DoJoin.Web.Framework.Components;
using DoJoin.Web.Framework.Factories;

namespace DoJoin.Web.Components;

public partial class WidgetViewComponent : DoJoinViewComponent
{
    protected readonly IWidgetModelFactory _widgetModelFactory;

    public WidgetViewComponent(IWidgetModelFactory widgetModelFactory)
    {
        _widgetModelFactory = widgetModelFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData = null)
    {
        var model = await _widgetModelFactory.PrepareRenderWidgetModelAsync(widgetZone, additionalData);

        //no data?
        if (!model.Any())
            return Content("");

        return View(model);
    }
}