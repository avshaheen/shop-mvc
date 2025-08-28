using Microsoft.AspNetCore.Mvc;
using DoJoin.Web.Framework.Components;
using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Models.Core;
using DoJoin.Services.Extend.Api;
using DoJoin.Web.Extend.Models;

namespace DoJoin.Web.Components;

public partial class ExploreCategoriesFilterViewComponent : DoJoinViewComponent
{
    protected readonly IApiHelper _apiHelper;
    protected readonly AppSettings _appSettings;

    public ExploreCategoriesFilterViewComponent(IApiHelper apiHelper, AppSettings appSettings)
    {
        _apiHelper = apiHelper;
        _appSettings = appSettings;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var response = await _apiHelper.RestSharpAsync<List<HomeCategoryAM>>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/Categories", HttpMethod.Get, IsCached: true);

        var model = new BaseFrontResponseModel<List<HomeCategoryAM>>()
        {
            Success = response.Success,
            Result = response.Result,
            Message = response.Message
        };

        return View(model);
    }
}