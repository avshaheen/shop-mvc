using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Localization;
using DoJoin.Web.Extend.Factories;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components
{
    public class CartItemCountComponent : DoJoinViewComponent
    {
        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        protected readonly ICartItemModelFactory _cartItemModelFactory;
        public CartItemCountComponent(IApiHelper apiHelper,
            ILogger logger,
            AppSettings appSettings,
            ICartItemModelFactory cartItemModelFactory,
             ILocalizationService localizationService)
        {
            _apiHelper = apiHelper;
            _logger = logger;
            _appSettings = appSettings;
            _localizationService = localizationService;
            _cartItemModelFactory = cartItemModelFactory;
        }
        [HttpGet]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await _apiHelper.RestSharpAsync<int>(_appSettings.Get<ApiConfig>().BaseUriCore,
                     $"/Cart/Items", HttpMethod.Get);
            var model = new BaseResponseModel<int>()
            {
                Message = response.Message,
                Result = response.Result,
                Status = response.Status,
                Success = response.Success,
                RedirectUrl = response.RedirectUrl,
            };
            return View(model);
        }


    }
}
