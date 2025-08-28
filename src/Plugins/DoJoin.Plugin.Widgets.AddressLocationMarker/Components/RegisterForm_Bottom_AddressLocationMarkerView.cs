using DoJoin.Plugin.Common.Framework;
using DoJoin.Web.Areas.Admin.Models.Common;
using DoJoin.Web.Models.Customer;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Components
{
    [ViewComponent(Name = "RegisterForm_Bottom_AddressLocationMarkerView")]
    public class RegisterForm_Bottom_AddressLocationMarkerView : ViewComponent
    {
        /// <returns>A task that represents the asynchronous operation</returns>
        public Task<IViewComponentResult> InvokeAsync(string widgetZone,RegisterModel additionalData)
        {

            if (additionalData == null)
                return Task.FromResult<IViewComponentResult>(Content(""));

            var model = additionalData;
            return Task.FromResult<IViewComponentResult>(View(model));

        }

    }
}
