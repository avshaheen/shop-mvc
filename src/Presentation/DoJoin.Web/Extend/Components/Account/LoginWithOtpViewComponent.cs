using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components
{
    public class LoginWithOtpViewComponent : DoJoinViewComponent
    {

        public LoginWithOtpViewComponent() { }

        [HttpGet]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return await Task.FromResult<IViewComponentResult>(View());
        }

    }
}