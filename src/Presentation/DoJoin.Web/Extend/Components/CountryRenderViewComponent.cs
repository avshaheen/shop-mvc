using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components
{
    public class CountryRenderViewComponent : DoJoinViewComponent
    {
        [HttpGet]
        public async Task<IViewComponentResult> InvokeAsync(string code)
        {
            return View(model:code);
        }

    }
}