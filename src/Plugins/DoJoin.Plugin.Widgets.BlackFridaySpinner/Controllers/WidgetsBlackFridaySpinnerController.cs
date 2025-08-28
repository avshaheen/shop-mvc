using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Plugin.Widgets.WidgetsBlackFridaySpinner.Models;
using DoJoin.Services.Configuration;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Localization;
using DoJoin.Services.Media;
using DoJoin.Services.Messages;
using DoJoin.Services.Security;
using DoJoin.Web.Controllers;
using DoJoin.Web.Extend.Infrastructure.Mapper;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DoJoin.Plugin.Widgets.BlackFridaySpinner.Controllers;

[AutoValidateAntiforgeryToken]
public class WidgetsBlackFridaySpinnerController : BaseApiController
{
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IPermissionService _permissionService;
    protected readonly IPictureService _pictureService;
    protected readonly ISettingService _settingService;
    protected readonly IStoreContext _storeContext;
    protected readonly IWorkContext _workContext;
    protected readonly ICustomerService _customerService;
    protected readonly AppSettings _appSettings;
    protected readonly IApiHelper _apiHelper;

    public WidgetsBlackFridaySpinnerController(ILocalizationService localizationService,
        INotificationService notificationService,
        IPermissionService permissionService,
        IPictureService pictureService,
        ISettingService settingService,
        IStoreContext storeContext,
        IWorkContext workContext,
        ICustomerService customerService,
        AppSettings appSettings,
        IApiHelper apiHelper
        )
    {
        _localizationService = localizationService;
        _notificationService = notificationService;
        _permissionService = permissionService;
        _pictureService = pictureService;
        _settingService = settingService;
        _storeContext = storeContext;
        _workContext = workContext;
        _customerService = customerService;
        _appSettings = appSettings;
        _apiHelper = apiHelper;
    }

    public virtual IActionResult BlackFridayPage()
    {

        return View("~/Plugins/Widgets.BlackFridaySpinner/Views/WidgetsBlackFridaySpinner/BlackFridayPage.cshtml");
    }
    public async virtual Task<IActionResult> SpinnerPagePrize(int Id)
    {
        var currentCustomer = await _workContext.GetCurrentCustomerAsync();
        if (!await _customerService.IsRegisteredAsync(currentCustomer))
            return await RedirectToRouteAsync("CampainPage", true);


        var t = Task.Run(async delegate
        {
            await Task.Delay(10000);
            return 42;
        });
        t.Wait();

        var response = await _apiHelper.RestSharpAsync<CampignPrizeAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
                  $"/Orders/RedeemCampaignPrize?campaignPrizeId={Id}", HttpMethod.Post);


        if (response.Result == null)
            return await RedirectToRouteAsync("CampainPage", false);


       if (response.Result.HasSeen)
           return await RedirectToRouteAsync("OrderDetails", values: new { orderId = response.Result.OrderId });




        var model = response.Result.ToModel<CampignPrizeModel>();

        var defaultList = new List<CampignPrizeItemsModel>();
        defaultList.Add(new CampignPrizeItemsModel()
        {
            ActivityImageUrl = "",
            Chance = 0,
            PackageName = "",
            PackageId = 7538,
            ActivityName = "Global Village",
        });

        defaultList.Add(new CampignPrizeItemsModel()
        {
            ActivityImageUrl = "",
            Chance = 0,
            PackageName = "",
            PackageId = 2864,
            ActivityName = "The OUT: Arabian Tent",
        });

        defaultList.Add(new CampignPrizeItemsModel()
        {
            ActivityImageUrl = "",
            Chance = 0,
            PackageName = "",
            PackageId = 153,
            ActivityName = "Ferrari World Abu Dhabi",
        });

        defaultList.Add(new CampignPrizeItemsModel()
        {
            ActivityImageUrl = "",
            Chance = 0,
            PackageName = "",
            PackageId = 29,
            ActivityName = "Helicopter Dubai Tour",
        });

        defaultList.Add(new CampignPrizeItemsModel()
        {
            ActivityImageUrl = "",
            Chance = 0,
            PackageName = "",
            PackageId = 7347,
            ActivityName = "The OUT: Mini Caravan",
        });

        defaultList.Add(new CampignPrizeItemsModel()
        {
            ActivityImageUrl = "",
            Chance = 0,
            PackageName = "",
            PackageId = 1682,
            ActivityName = "Shydive Dubai: The Palm Drop Zone",
        });

        defaultList.Add(new CampignPrizeItemsModel()
        {
            ActivityImageUrl = "",
            Chance = 0,
            PackageName = "",
            PackageId = 7556,
            ActivityName = "2 Nights Wednesday Sailing Cruise",
        });

        ///////test/////////////////////////////////////////
        //defaultList.Add(new CampignPrizeItemsModel()
        //{
        //    ActivityImageUrl = "",
        //    Chance = 0,
        //    PackageName = "",
        //    PackageId = 5616,
        //    ActivityName = "Global Village",
        //});

        //defaultList.Add(new CampignPrizeItemsModel()
        //{
        //    ActivityImageUrl = "",
        //    Chance = 0,
        //    PackageName = "",
        //    PackageId = 5617,
        //    ActivityName = "The Out: Arabian Tent",
        //});

        //defaultList.Add(new CampignPrizeItemsModel()
        //{
        //    ActivityImageUrl = "",
        //    Chance = 0,
        //    PackageName = "",
        //    PackageId = 5618,
        //    ActivityName = "Ferrari Worl Abu Dhabi",
        //});

        //defaultList.Add(new CampignPrizeItemsModel()
        //{
        //    ActivityImageUrl = "",
        //    Chance = 0,
        //    PackageName = "",
        //    PackageId = 5620,
        //    ActivityName = "Helicopter Dubai Tour",
        //});

        //defaultList.Add(new CampignPrizeItemsModel()
        //{
        //    ActivityImageUrl = "",
        //    Chance = 0,
        //    PackageName = "",
        //    PackageId = 5619,
        //    ActivityName = "The OUT: Mini Carvan",
        //});

        //defaultList.Add(new CampignPrizeItemsModel()
        //{
        //    ActivityImageUrl = "",
        //    Chance = 0,
        //    PackageName = "",
        //    PackageId = 5621,
        //    ActivityName = "Shydive Dubai: The Palm Drom Zone",
        //});

        //defaultList.Add(new CampignPrizeItemsModel()
        //{
        //    ActivityImageUrl = "",
        //    Chance = 0,
        //    PackageName = "",
        //    PackageId = 1,
        //    ActivityName = "2 Nights Wednesday Sailing Cruise",
        //});


        var responseActivities = defaultList.Where(i=> !model.Items.Select(i => i.PackageId).Contains(i.PackageId)).ToList();

        foreach (var item in model.Items) {
            var targetItem = defaultList.Where(i => i.PackageId == item.PackageId);
            item.Chance = 1000000;
            item.Active = true;
            item.ActivityName= targetItem.Any() ? targetItem.FirstOrDefault().ActivityName : item.ActivityName;
        }
        try
        {
            var countGroupBy = model.Items.GroupBy(i => i.PackageId).Count();


            if (countGroupBy < 7)
            {
                for (var i = 0; i < 7 - countGroupBy; i++)
                {
                    var activity = responseActivities[i];
                    model.Items.Add(new CampignPrizeItemsModel()
                    {
                        ActivityImageUrl = activity.ActivityImageUrl,
                        Chance = 0,
                        PackageName = "",
                        PackageId= activity.PackageId,
                        ActivityName = activity.ActivityName,
                    });
                }
            }

            int entityId = 0;
            foreach (var item in model.Items)
            {
                item.Id = entityId;
                entityId++;
            }

        } catch (Exception ex) {
        }

        return View("~/Plugins/Widgets.BlackFridaySpinner/Views/WidgetsBlackFridaySpinner/BlackFridayPagePrize.cshtml", model);

    }
    public virtual async Task<IActionResult> CampaignChargeWallet(CampaignChargeWalletPayload body)
    {
        var currentCustomer = await _workContext.GetCurrentCustomerAsync();
        if (!await _customerService.IsRegisteredAsync(currentCustomer))
            return await RedirectToRouteAsync("CampainPage", true);

        var response = await _apiHelper.RestSharpAsync<CampaignChargeWalletAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
            "/Promotion/CampaignChargeWallet", HttpMethod.Post, body);

        if (response.Success)
        {
            response.Message = "Success";
            response.Success = true;

            if (!string.IsNullOrWhiteSpace(response.Result.PaymentLink))
                response.RedirectUrl = response.Result.PaymentLink;
            return Json(response);
        }

        return Json(response);

    }
}