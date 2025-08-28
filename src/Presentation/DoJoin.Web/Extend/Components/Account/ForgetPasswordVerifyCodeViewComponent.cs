using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Services.Catalog;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Directory;
using DoJoin.Services.Extend.Api;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components
{
    public class ForgetPasswordVerifyCodeViewComponent : DoJoinViewComponent
    {
        protected readonly ICatalogModelFactory _catalogModelFactory;
        protected readonly IWorkContext _workContext;
        protected readonly ICustomerService _customerService;
        protected readonly IApiHelper _apiHelper;
        protected readonly AppSettings _appSettings;
        protected readonly IPriceFormatter _priceFormatter;
        protected readonly IGenericAttributeService _genericAttributeService;
        protected readonly ICurrencyService _currencyService;

        public ForgetPasswordVerifyCodeViewComponent(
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
            return await Task.FromResult<IViewComponentResult>(View());
        }

    }
}