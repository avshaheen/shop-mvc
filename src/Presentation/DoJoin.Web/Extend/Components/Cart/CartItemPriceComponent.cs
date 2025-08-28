using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Localization;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components
{
    public class CartItemPriceComponent : DoJoinViewComponent
    {
        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        public CartItemPriceComponent(IApiHelper apiHelper,
            ILogger logger,
            AppSettings appSettings,
             ILocalizationService localizationService)
        {
            _apiHelper = apiHelper;
            _logger = logger;
            _appSettings = appSettings;
            _localizationService = localizationService;
        }
        [HttpGet]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await _apiHelper.RestSharpAsync<double>(_appSettings.Get<ApiConfig>().BaseUriCore,
                     $"/Cart/Items", HttpMethod.Get);
            var model = new BaseResponseModel<double>()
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
