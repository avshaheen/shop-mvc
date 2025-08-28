using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Services.Catalog;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;
using DoJoin.Web.Extend.Models.Account;
using DoJoin.Services.Directory;

namespace DoJoin.Web.Extend.Components
{
    public class SignUpViewComponent : DoJoinViewComponent
    {
        protected readonly ICatalogModelFactory _catalogModelFactory;
        protected readonly IWorkContext _workContext;
        protected readonly ICustomerService _customerService;
        protected readonly IApiHelper _apiHelper;
        protected readonly AppSettings _appSettings;
        protected readonly IPriceFormatter _priceFormatter;
        protected readonly IGenericAttributeService _genericAttributeService;
        protected readonly ICurrencyService _currencyService;

        public SignUpViewComponent(
       ICatalogModelFactory catalogModelFactory,
       IWorkContext workContext,
       ICustomerService customerService,
       IApiHelper apiHelper,
       AppSettings appSettings,
       IPriceFormatter priceFormatter,
       IGenericAttributeService genericAttributeService,
       ICurrencyService currencyService
       )
        {
            _catalogModelFactory = catalogModelFactory;
            _workContext = workContext;
            _customerService = customerService;
            _apiHelper = apiHelper;
            _appSettings = appSettings;
            _priceFormatter = priceFormatter;
            _genericAttributeService = genericAttributeService;
            _currencyService = currencyService;
        }

        [HttpGet]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            if (await _customerService.IsRegisteredAsync(customer))
                return Content("");

            var result = new SignUpModel();

            var settings = await _apiHelper.RestSharpAsync<AppSettingAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/AppSettings", HttpMethod.Get, IsCached: true);

            if (settings.Success)
            {
                result.NewUserPoint = settings.Result.NewUserPoint;
                var pointToAedConversionRate = settings.Result.PointToAedConversionRate * settings.Result.NewUserPoint;
                result.newUserPointValue = await pointToAedConversionRate.RenderPriceAsync();
            }
            return View(result);
        }

    }
}