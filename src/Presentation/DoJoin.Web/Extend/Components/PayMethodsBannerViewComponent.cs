using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Services.Catalog;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Directory;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core;
using DoJoin.Services.Extend.Models.Core.Wallet;
using DoJoin.Services.Extend.Models.Identity.Account;
using DoJoin.Web.Extend.Models.Home;
using DoJoin.Web.Extend.Factories;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;
using DoJoin.Services.Localization;
using DoJoin.Web.Extend.Models;
using DocumentFormat.OpenXml.EMMA;

namespace DoJoin.Web.Components;

public partial class PayMethodsBannerViewComponent : DoJoinViewComponent
{
    protected readonly IWorkContext _workContext;
    protected readonly ICustomerService _customerService;
    protected readonly IApiHelper _apiHelper;
    protected readonly AppSettings _appSettings;
    protected readonly IPriceFormatter _priceFormatter;
    protected readonly IGenericAttributeService _genericAttributeService;
    protected readonly ICurrencyService _currencyService;
    protected readonly IProfileModelFactory _profileModelFactory;
    protected readonly ILanguageService  _languageService;
    protected readonly IHttpContextAccessor _httpContextAccessor;


    public PayMethodsBannerViewComponent(
        IWorkContext workContext,
        ICustomerService customerService,
        IApiHelper apiHelper,
        AppSettings appSettings,
        IPriceFormatter priceFormatter,
        IGenericAttributeService genericAttributeService,
        ICurrencyService currencyService,
        IProfileModelFactory profileModelFactory,
         ILanguageService languageService,
         IHttpContextAccessor httpContextAccessor

        )
    {
        _workContext = workContext;
        _customerService = customerService;
        _apiHelper = apiHelper;
        _appSettings = appSettings;
        _priceFormatter = priceFormatter;
        _genericAttributeService = genericAttributeService;
        _currencyService = currencyService;
        _profileModelFactory = profileModelFactory;
        _languageService = languageService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var settings = await _apiHelper.RestSharpAsync<AppSettingAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/AppSettings", HttpMethod.Get, IsCached: true);

        if (!settings.Success || settings.Result == null)
            return Content("");


        return View((settings.Result.IsTabbyEnabled && !(_httpContextAccessor.HttpContext?.Request?.Cookies["source"] == "0"), settings.Result.IsTamaraEnabled && !(_httpContextAccessor.HttpContext?.Request?.Cookies["source"] == "0")));

    }
}