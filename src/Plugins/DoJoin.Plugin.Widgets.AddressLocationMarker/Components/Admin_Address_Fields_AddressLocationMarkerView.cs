using DoJoin.Plugin.Common.Framework;
using DoJoin.Web.Areas.Admin.Models.Common;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Components
{
    [ViewComponent(Name = "admin_address_fields_AddressLocationMarkerView")]
    public class Admin_Address_Fields_AddressLocationMarkerView : ViewComponent
    {
        /// <returns>A task that represents the asynchronous operation</returns>
        public Task<IViewComponentResult> InvokeAsync(string widgetZone,AddressModel additionalData)
        {

            if (additionalData == null)
                return Task.FromResult<IViewComponentResult>(Content(""));

            var model = additionalData;
            return Task.FromResult<IViewComponentResult>(View(model));

        }

    }
}
