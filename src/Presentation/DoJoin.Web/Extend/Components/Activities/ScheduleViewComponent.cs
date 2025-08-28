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

    public class ScheduleViewComponent : DoJoinViewComponent
    {
        protected readonly IApiHelper _apiHelper;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        protected readonly IActivitiesModelFactory _activitiesModelFactory;

        public ScheduleViewComponent(IApiHelper apiHelper,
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
        [HttpGet]
        public async Task<IViewComponentResult> InvokeAsync(int ActivitiesId, int? comboId,string timeZone)
        {

            var response = await _apiHelper.RestSharpAsync<List<ScheduleDateAM>>
                    (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/{ActivitiesId}/Schedules?comboId={comboId}", HttpMethod.Get);

            var model = await _activitiesModelFactory.PrepareSchedulesModelFactoryAsync(response, new ScheduleDateModel());


            model.ComboId = comboId;
            model.TimeZone = timeZone;
            model.JoiningType = JoiningType.PackageFirst;
            return View(model);
        }

    }
}