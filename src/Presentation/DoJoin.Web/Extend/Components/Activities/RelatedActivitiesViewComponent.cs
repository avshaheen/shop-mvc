using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Helpers;
using DoJoin.Services.Localization;
using DoJoin.Web.Extend.Factories;
using DoJoin.Web.Extend.Models.Activities;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components
{
    public class RelatedActivitiesViewComponent : DoJoinViewComponent
    {
        protected readonly IApiHelper _apiHelper;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        protected readonly IActivitiesModelFactory _activitiesModelFactory;
        protected readonly IUserAgentHelper _userAgentHelper;

        public RelatedActivitiesViewComponent(IApiHelper apiHelper,
            AppSettings appSettings,
            ILocalizationService localizationService,
            IActivitiesModelFactory activitiesModelFactory,
            IUserAgentHelper userAgentHelper
        )
        {
            _apiHelper = apiHelper;
            _appSettings = appSettings;
            _localizationService = localizationService;
            _activitiesModelFactory = activitiesModelFactory;
            _userAgentHelper = userAgentHelper;
        }

        public async Task<IViewComponentResult> InvokeAsync(int activitiesId, int limit=10)
        {
            if (_userAgentHelper.IsSearchEngine())
                return Content("");


            var response = await _apiHelper.RestSharpAsync<List<ReletedActivityAM>>
                  (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/{activitiesId}/Related?limit={limit}", HttpMethod.Get);

            var model = await _activitiesModelFactory.PrepareRelatedActivitiesModelFactoryAsync(response, new ReletedActivityModel(), activitiesId);

            return View(model);
        }

    }
}
