using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;
using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Localization;
using DoJoin.Web.Extend.Factories;
using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Web.Extend.Models.Activities;

namespace DoJoin.Web.Extend.Components
{
    public class ExtraDiscountsViewComponent : DoJoinViewComponent
    {
        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        protected readonly IActivitiesModelFactory _activitiesModelFactory;

        public ExtraDiscountsViewComponent(IApiHelper apiHelper,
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
            var response = await _apiHelper.RestSharpAsync<List<ActivityExtraDiscountAM>>
                (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/ExtraDiscountBadge", HttpMethod.Get);

            var model = await _activitiesModelFactory.PrepareExtraDiscountsModelFactoryAsync(response, new ActivityExtraDiscountModel());

            return View(model);
        }
    }
}
