using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core.Promotion;
using DoJoin.Services.Localization;
using DoJoin.Web.Controllers;
using DoJoin.Web.Extend.Models;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Controllers
{
    public class PromotionController : BaseApiController
    {
        #region Fields

        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;

        #endregion

        #region Ctor
        public PromotionController(IApiHelper apiHelper,
            ILogger logger,
            AppSettings appSettings,
             ILocalizationService localizationService)
        {
            _apiHelper = apiHelper;
            _logger = logger;
            _appSettings = appSettings;
            _localizationService = localizationService;
        }
        #endregion
        #region Actions

        [HttpGet]
        public async Task<IActionResult> PromotionDiscounts()
        {

            var response = await _apiHelper.RestSharpAsync<List<UserDiscountAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
             $"/Promotion/Discounts", HttpMethod.Get);
            var model = new BaseFrontResponseModel<List<UserDiscountAM>>()
            {
                Message = response.Message,
                Result = response.Result,
                Success = response.Success,
            };
            return View(model);

        }
        [HttpGet]
        public async Task<IActionResult> Discounts()
        {

            var response = await _apiHelper.RestSharpAsync<List<UserDiscountAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
             $"/Promotion/Discounts", HttpMethod.Get);

            var model = new BaseFrontResponseModel<List<UserDiscountAM>>()
            {
                Message = response.Message,
                Result = response.Result,
                Success = response.Success,
            };
            return View(model);

        }
        [HttpPost]
        public async Task<IActionResult> RedeemGiftCard([FromBody] PromotionCodeAM body)
        {
            var requestBody = Newtonsoft.Json.JsonConvert.SerializeObject(body);

            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriCore,
             $"/Promotion/RedeemGiftCard", HttpMethod.Post, requestBody);

            var model = new BaseFrontResponseModel<object>()
            {
                Message = response.Message,
                Result = response.Result,
                Success = response.Success,
            };
            return View(model);

        }

        #endregion



    }
}
