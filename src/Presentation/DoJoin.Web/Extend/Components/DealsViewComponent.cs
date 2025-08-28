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
using DoJoin.Web.Extend.Models.Activities;
using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Web.Components;

public partial class DealsViewComponent : DoJoinViewComponent
{
    protected readonly IWorkContext _workContext;
    protected readonly ICustomerService _customerService;
    protected readonly IApiHelper _apiHelper;
    protected readonly AppSettings _appSettings;
    protected readonly IPriceFormatter _priceFormatter;
    protected readonly IGenericAttributeService _genericAttributeService;
    protected readonly ICurrencyService _currencyService;
    protected readonly IProfileModelFactory _profileModelFactory;
    protected readonly IActivitiesModelFactory _activitiesModelFactory;


    public DealsViewComponent(
        IWorkContext workContext,
        ICustomerService customerService,
        IApiHelper apiHelper,
        AppSettings appSettings,
        IPriceFormatter priceFormatter,
        IGenericAttributeService genericAttributeService,
        ICurrencyService currencyService,
        IProfileModelFactory profileModelFactory,
        IActivitiesModelFactory activitiesModelFactory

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
        _activitiesModelFactory = activitiesModelFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync(ExtraDiscountCommand additionalData)
    {
        var model = new DealsModel();

        //get activities
        string urlQuery = "";
        if (additionalData!=null)
         urlQuery = await _activitiesModelFactory.PrepareExtraDiscountCommandAsync(additionalData);

        var response = await _apiHelper.RestSharpAsync<List<ActivityExtraDiscountAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
           $"/Activities/ExtraDiscounts?{urlQuery}", HttpMethod.Get);

        if (!response.Success)
            return Content("");

        model.Success = response.Success;
        model.Result = response.Result;
        model.Message = response.Message;

        return View(model);
    }
}