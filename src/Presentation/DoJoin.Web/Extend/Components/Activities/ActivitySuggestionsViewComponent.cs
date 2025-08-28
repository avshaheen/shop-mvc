using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Localization;
using DoJoin.Web.Extend.Factories;
using DoJoin.Web.Extend.Models.Activities;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components
{
    public class ActivitySuggestionsViewComponent : DoJoinViewComponent
    {
        protected readonly IApiHelper _apiHelper;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        protected readonly IActivitiesModelFactory _activitiesModelFactory;

        public ActivitySuggestionsViewComponent(IApiHelper apiHelper,
            AppSettings appSettings,
             ILocalizationService localizationService,
             IActivitiesModelFactory activitiesModelFactory
            )
        {
            _apiHelper = apiHelper;
            _appSettings = appSettings;
            _localizationService = localizationService;
            _activitiesModelFactory = activitiesModelFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await _apiHelper.RestSharpAsync<List<ActivitySummeryAM>>
                     (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/Suggestions", HttpMethod.Get,IsCached:true);

            var model = await _activitiesModelFactory.PrepareActivitySummeryModelFactoryAsync(response, new ActivitySummeryModel(),source:Convert.ToString((int)LogSource.Activity_Suggestion));

            return View(model);
        }

    }
}
