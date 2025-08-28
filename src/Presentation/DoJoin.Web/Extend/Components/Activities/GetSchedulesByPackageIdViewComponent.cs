using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Localization;
using DoJoin.Web.Extend.Factories;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;
using DoJoin.Web.Extend.Models.Activities;

namespace DoJoin.Web.Extend.Components
{
    public class GetSchedulesByPackageIdViewComponent : DoJoinViewComponent
    {
        protected readonly IApiHelper _apiHelper;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        protected readonly IActivitiesModelFactory _activitiesModelFactory;

        public GetSchedulesByPackageIdViewComponent(IApiHelper apiHelper,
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
        public async Task<IViewComponentResult> InvokeAsync(int packageId, int? comboId)
        {
            var response = await _apiHelper.RestSharpAsync<List<ScheduleDateAM>>
                      (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/Packages/{packageId}/Schedules?comboId={comboId}", HttpMethod.Get);

            var model = await _activitiesModelFactory.PrepareSchedulesModelFactoryAsync(response, new ScheduleDateModel() { ComboId = comboId });
            model.JoiningType = JoiningType.ScheduleFirst;

            return View("/Themes/MainTheme/Views/Activities/Components/Schedule/Default.cshtml", model);
        }

    }
}