using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Localization;
using DoJoin.Web.Extend.Factories;
using DoJoin.Web.Extend.Models.Activities;
using DoJoin.Web.Framework.Components;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Components
{
    public class GetPackagesViewComponent : DoJoinViewComponent
    {
        protected readonly IApiHelper _apiHelper;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        protected readonly IActivitiesModelFactory _activitiesModelFactory;

        public GetPackagesViewComponent(IApiHelper apiHelper,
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
        public async Task<IViewComponentResult> InvokeAsync(int activitiesId, int? comboId)
        {
            var response = await _apiHelper.RestSharpAsync<List<PackageAM>>
            (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/{activitiesId}/Packages?comboId={comboId}", HttpMethod.Get);

            var model = await _activitiesModelFactory.PreparePackagesModelFactoryAsync(response, new PackageModel());

            return View(model);
        }

    }
}