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

namespace DoJoin.Web.Components;

public partial class HeaderViewComponent : DoJoinViewComponent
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


    public HeaderViewComponent(
        IWorkContext workContext,
        ICustomerService customerService,
        IApiHelper apiHelper,
        AppSettings appSettings,
        IPriceFormatter priceFormatter,
        IGenericAttributeService genericAttributeService,
        ICurrencyService currencyService,
        IProfileModelFactory profileModelFactory,
         ILanguageService languageService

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
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var result = new HeaderModel();

        var customer = await _workContext.GetCurrentCustomerAsync();
        result.IsLogedIn = await _customerService.IsRegisteredAsync(customer);

        if (result.IsLogedIn)
        {
            var wallet = await _apiHelper.RestSharpAsync<WalletAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
               $"/Wallet", HttpMethod.Get);

            var settings = await _apiHelper.RestSharpAsync<AppSettingAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/AppSettings", HttpMethod.Get, IsCached: true);

            result.LanguageName = (await _workContext.GetWorkingLanguageAsync()).Name;
            result.CurrencyName = (await _workContext.GetWorkingCurrencyAsync()).CurrencyCode;

            if (wallet.Success && settings.Success)
            {
                var total = (wallet.Result.PointBalance * settings.Result.PointToAedConversionRate) + wallet.Result.WalletBalance;

                result.AvailablePoints = wallet.Result.PointBalance;
                result.TotalAssets = await total.RenderPriceAsync();
            }
       

        var cartItemCount = await _apiHelper.RestSharpAsync<int?>(_appSettings.Get<ApiConfig>().BaseUriCore,
                           $"/Cart/Items/Count", HttpMethod.Get);

        if (cartItemCount.Success && cartItemCount.Result != null)
        {
            result.CartBubbleNumber = cartItemCount.Result.Value;
        }


        var notifCount = await _apiHelper.RestSharpAsync<int>(_appSettings.Get<ApiConfig>().BaseUriNotif,
                           $"/UnreadCount", HttpMethod.Get);

        if (notifCount.Success)
        {
            result.NotifBubbleNumber = notifCount.Result;


        }
        result.FullName = await _profileModelFactory.GetCustomerFullNameAsync(customer);
        result.AvatarImage = await _genericAttributeService.GetAttributeAsync<string>(customer, nameof(ApplicationTokenAM.UserProfile.Avatar));
        result.IsVendor = await _genericAttributeService.GetAttributeAsync<bool>(customer, nameof(ApplicationTokenAM.UserProfile.IsVendor));
        }

        result.ShowLanguage = _languageService.GetAllLanguages().Count() > 1;
        result.ShowCurrency = (await _currencyService.GetAllCurrenciesAsync()).Count() > 1;

        //prepare  headernav
        var categories = await _apiHelper.RestSharpAsync<List<HomeCategoryAM>>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/Categories", HttpMethod.Get, IsCached: true);
        if (categories.Result != null && categories.Success)
        {
            foreach (var category in categories.Result)
            {
                category.Url = (await _apiHelper.GetCategorySeoSectionAsync(category.Id)).Url;
                result.Categories.Add(category);
            }
        }

        var collections = await _apiHelper.RestSharpAsync<List<HomeCollectionAM>>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/Collections", HttpMethod.Get, IsCached: true);
        if (collections.Result != null && collections.Success)
        {
            foreach (var collection in collections.Result)
            {
                collection.Url = (await _apiHelper.GetCollectionSeoSectionAsync(collection.Id)).Url;
                result.Collections.Add(collection);
            }
        }
        return View(result);

    }
}