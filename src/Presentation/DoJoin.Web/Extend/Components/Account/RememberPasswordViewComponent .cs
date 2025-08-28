using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components
{
    public class RememberPasswordViewComponent : DoJoinViewComponent
    {

        public RememberPasswordViewComponent() { }

        [HttpGet]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return await Task.FromResult<IViewComponentResult>(View());
        }

    }
}