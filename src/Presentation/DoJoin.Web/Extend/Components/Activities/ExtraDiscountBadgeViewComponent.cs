using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;
using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Localization;
using DoJoin.Web.Extend.Factories;
using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Web.Extend.Components
{
    public class ExtraDiscountBadgeViewComponent : DoJoinViewComponent
    {
        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        protected readonly IActivitiesModelFactory _activitiesModelFactory;

        public ExtraDiscountBadgeViewComponent(IApiHelper apiHelper,
            ILogger logger,
            AppSettings appSettings,
             ILocalizationService localizationService,
             IActivitiesModelFactory activitiesModelFactory
            )
        {
            _apiHelper = apiHelper;
            _logger = logger;
            _appSettings = appSettings;
            _localizationService = localizationService;
            _activitiesModelFactory = activitiesModelFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await _apiHelper.RestSharpAsync<ExtraDiscountBadgeAM>
                (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/ExtraDiscountBadge", HttpMethod.Get);

            var model = await _activitiesModelFactory.PrepareExtraDiscountsBadgeModelFactoryAsync(response, new ExtraDiscountBadgeModel());

            return View(model);
        }
    }
}

