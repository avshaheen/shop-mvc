using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Core.Http.Extensions;
using DoJoin.Services.Configuration;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Localization;
using DoJoin.Services.Media;
using DoJoin.Services.Messages;
using DoJoin.Services.Security;
using DoJoin.Web.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Plugin.Widgets.WebViewAffiliates.Controllers;

[AutoValidateAntiforgeryToken]
public class WidgetsWebViewAffiliatesController : BaseApiController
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

    public WidgetsWebViewAffiliatesController(ILocalizationService localizationService,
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

    public virtual ActionResult ApplyAffiliate(string source,string auth_token,string comera_transaction_id)
    {
        if (!string.IsNullOrWhiteSpace(source))
        HttpContext.Response.Cookies.Append("source", source, new CookieOptions
        {
            Path = "/",
            HttpOnly = true,
            Secure = true, // Use only with HTTPS
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(365)
        });

        if (!string.IsNullOrWhiteSpace(auth_token))
            HttpContext.Response.Cookies.Append("auth_token", auth_token, new CookieOptions
            {
                Path = "/",
                HttpOnly = true,
                Secure = true, // Use only with HTTPS
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(365)
            });

        if (!string.IsNullOrWhiteSpace(comera_transaction_id))
            HttpContext.Response.Cookies.Append("comera_transaction_id", comera_transaction_id, new CookieOptions
            {
                Path = "/",
                HttpOnly = true,
                Secure = true, // Use only with HTTPS
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(365)
            });


        return RedirectToRoute("HomePage");
    }

}