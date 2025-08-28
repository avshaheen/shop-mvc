using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Services.Catalog;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core;
using DoJoin.Web.Extend.Models.Home;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components;

public partial class HomePopUPViewComponent : DoJoinViewComponent
{
    protected readonly ICatalogModelFactory _catalogModelFactory;
    protected readonly IWorkContext _workContext;
    protected readonly ICustomerService _customerService;
    protected readonly IApiHelper _apiHelper;
    protected readonly AppSettings _appSettings;
    protected readonly IPriceFormatter _priceFormatter;
    protected readonly IGenericAttributeService _genericAttributeService;

    public HomePopUPViewComponent(
        ICatalogModelFactory catalogModelFactory,
        IWorkContext workContext,
        ICustomerService customerService,
        IApiHelper apiHelper,
        AppSettings appSettings,
        IPriceFormatter priceFormatter,
        IGenericAttributeService genericAttributeService
        )
    {
        _catalogModelFactory = catalogModelFactory;
        _workContext = workContext;
        _customerService = customerService;
        _apiHelper = apiHelper;
        _appSettings = appSettings;
        _priceFormatter = priceFormatter;
        _genericAttributeService = genericAttributeService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {

        var response = await _apiHelper.RestSharpAsync<PopUpAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/Popup", HttpMethod.Get);
        var model = new PopUpModel()
        {
            Result = response.Result
        };
        if (response.Success && response.Result != null)
        {
            var _lastPopUPUpdateTime = await _genericAttributeService.GetAttributeAsync<DateTime?>(await _workContext.GetCurrentCustomerAsync(), "LastPopUPUpdateTime");
            await _genericAttributeService.SaveAttributeAsync<DateTimeOffset>(await _workContext.GetCurrentCustomerAsync(), "LastPopUPUpdateTime", response.Result.UpdateTime);

            if (_lastPopUPUpdateTime.HasValue)
            {

                if (_lastPopUPUpdateTime.Value.AddHours(8) > DateTime.UtcNow)
                {
                    model.Success = true;
                    return View(model);
                }
                else
                {
                    if (_lastPopUPUpdateTime.Value == response.Result.UpdateTime)
                    {
                        return Content("");
                    }
                    else
                    {
                        model.Success = true;
                        return View(model);
                    }

                }


            }
            else
            {
                model.Success = true;
                return View(model);
            }

        }
        else
            return Content("");

    }
}