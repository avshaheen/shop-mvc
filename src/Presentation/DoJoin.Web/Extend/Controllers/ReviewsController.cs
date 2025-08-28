using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Localization;
using ILogger = DoJoin.Services.Logging.ILogger;
using DoJoin.Web.Controllers;
using DoJoin.Web.Extend.Factories;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using DoJoin.Services.Extend.Models.Core.Reviews;
using DoJoin.Web.Extend.Models.Review;

namespace DoJoin.Web.Extend.Controllers
{
    public class ReviewsController : BaseApiController
    {
        #region Fields

        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;

        #endregion

        #region Ctor
        public ReviewsController(IApiHelper apiHelper,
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

        #region Utilities
        protected virtual async Task<string> PrepareReviewCommandAsync(ReviewCommand command)
        {
            try
            {
                var queryString = System.Web.HttpUtility.ParseQueryString(string.Empty);

                queryString.Add("Page", command.PageIndex > 0 ? command.PageIndex.ToString() : null);
                queryString.Add("PageSize", command.PageSize > 0 ? command.PageSize.ToString() : null);


                return queryString.ToString();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Exception on PrepareExploreActivitiesCommand command: {JsonSerializer.Serialize(command)}", ex);
                return "";
            }
        }

        #endregion
        #region Actions

        [HttpGet]
        public async Task<IActionResult> Reviews(ReviewCommand command)
        {
            var urlQuery = await PrepareReviewCommandAsync(command);
            var response = await _apiHelper.RestSharpAsync<List<OwnReviewAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
             $"/Refunds?{urlQuery}", HttpMethod.Get);
            var model = new ReviewModel()
            {
                Message = response.Message,
                Result = response.Result,
                Success = response.Success
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> RefundsInprogress()
        {

            var response = await _apiHelper.RestSharpAsync<NewReviewAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
             $"/Reviews", HttpMethod.Post);

            var model = new BaseResponseModel<NewReviewAM>()
            {
                Message = response.Message,
                Result = response.Result,
                Success = response.Success
            };
            return View(model);

        }
        #endregion

    }

}