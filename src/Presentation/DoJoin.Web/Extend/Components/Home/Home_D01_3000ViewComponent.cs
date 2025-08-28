using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Services.Catalog;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core;
using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Services.Extend.Models.Core.Wallet;
using DoJoin.Web.Extend.Models.Home;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components;

public partial class Home_D01_3000ViewComponent : DoJoinViewComponent
{
    protected readonly ICatalogModelFactory _catalogModelFactory;
    protected readonly IWorkContext _workContext;
    protected readonly ICustomerService _customerService;
    protected readonly IApiHelper _apiHelper;
    protected readonly AppSettings _appSettings;
    protected readonly IPriceFormatter _priceFormatter;
    protected readonly IGenericAttributeService _genericAttributeService;

    public Home_D01_3000ViewComponent(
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

    public async Task<IViewComponentResult> InvokeAsync(HomeSectionAM section)
    {

        if (section == null)
            return Content("");

        var model = new D013000Model()
        {
            HomeSection = section
        };

        var customer = await _workContext.GetCurrentCustomerAsync();
        var isRegistered = await _customerService.IsRegisteredAsync(customer);

        if (!isRegistered)
            return Content("");

        var penddingOrder = await _apiHelper.RestSharpAsync<List<OrderAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
          $"/Orders?orderStatuses=Pending", HttpMethod.Get);

        if (!penddingOrder.Success && penddingOrder.Result == null)
                return Content("");

        if (!penddingOrder.Result.Any())
            return Content("");


        model.PenddingOrder = penddingOrder.Result.FirstOrDefault();

         return View(model);


        

    }
}