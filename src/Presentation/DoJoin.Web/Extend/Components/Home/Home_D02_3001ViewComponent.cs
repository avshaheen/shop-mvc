using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.VariantTypes;
using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Services.Catalog;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Directory;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core;
using DoJoin.Services.Extend.Models.Core.Wallet;
using DoJoin.Web.Extend.Models.Home;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;
using static SkiaSharp.HarfBuzz.SKShaper;

namespace DoJoin.Web.Extend.Components;

public partial class Home_D02_3001ViewComponent : DoJoinViewComponent
{
    protected readonly ICatalogModelFactory _catalogModelFactory;
    protected readonly IWorkContext _workContext;
    protected readonly ICustomerService _customerService;
    protected readonly IApiHelper _apiHelper;
    protected readonly AppSettings _appSettings;
    protected readonly IPriceFormatter _priceFormatter;
    protected readonly IGenericAttributeService _genericAttributeService;
    protected readonly ICurrencyService _currencyService;

    public Home_D02_3001ViewComponent(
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

    public async Task<IViewComponentResult> InvokeAsync(HomeSectionAM section)
    {
        if (section == null)
            return Content("");

        var model = new D023001Model()
        {
            HomeSection = section
        };

        var customer = await _workContext.GetCurrentCustomerAsync();
        var settings = await _apiHelper.RestSharpAsync<AppSettingAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/AppSettings", HttpMethod.Get, IsCached: true);



        if (!settings.Success && settings.Result == null)
            return Content("");

        model.IsRegistered = await _customerService.IsRegisteredAsync(customer);

        if (!await _customerService.IsRegisteredAsync(customer))
        {
            var pointToAedConversionRate = settings.Result.PointToAedConversionRate * settings.Result.NewUserPoint;
            model.NewUserPointStr = await pointToAedConversionRate.RenderPriceAsync();

            return View(model);
        }
        else
        {
            var balance = await _apiHelper.RestSharpAsync<WalletAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Wallet", HttpMethod.Get);


            if (!balance.Success && balance.Result == null)
                return Content("");

            var totalBalance = balance.Result.WalletBalance + (balance.Result.PointBalance * settings.Result.PointToAedConversionRate);
            if ((totalBalance) >= (section.Attributes.WalletMinimumAmount > 0 ? section.Attributes.WalletMinimumAmount : 50))
            {

                model.TotalBalanceStr = await totalBalance.RenderPriceAsync();  
                model.FilterPriceFromVal = await _currencyService.ConvertFromPrimaryExchangeRateCurrencyAsync((decimal)(totalBalance + section.Attributes.walletAdditionAmount), await _workContext.GetWorkingCurrencyAsync());

                return View(model);
            }
            else
                return Content("");

        }




    }
}