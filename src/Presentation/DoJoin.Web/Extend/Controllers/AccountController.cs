using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core.Wallet;
using DoJoin.Services.Extend.Models.Core;
using DoJoin.Services.Extend.Models.Identity.Account;
using DoJoin.Services.Localization;
using DoJoin.Services.Logging;
using DoJoin.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using DoJoin.Web.Extend.Models.Account;
using DoJoin.Services.Extend.Models.Core.Promotion;
using DoJoin.Web.Extend.Models;
using DoJoin.Core.Domain.Customers;
using DoJoin.Web.Framework;
using DoJoin.Web.Extend.Models.Order;
using DoJoin.Core.Domain.Seo;
using DoJoin.Services.Seo;
using static SkiaSharp.HarfBuzz.SKShaper;

namespace DoJoin.Web.Extend.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class AccountController : BaseApiController
    {
        #region Fields

        protected readonly IApiHelper _apiHelper;
        protected readonly IWorkContext _workContext;
        protected readonly AppSettings _appSettings;
        protected readonly ICustomerService _customerService;
        protected readonly ILocalizationService _localizationService;
        protected readonly IGenericAttributeService _genericAttributeService;
        protected readonly ICustomerActivityService _customerActivityService;
        protected readonly SeoSettings _seoSettings;
        protected readonly IUrlRecordService _urlRecordService;

        #endregion

        #region Ctor

        public AccountController(
            IApiHelper apiHelper,
            IWorkContext workContext,
            AppSettings appSettings,
             ICustomerService customerService,
             ILocalizationService localizationService,
             IGenericAttributeService genericAttributeService,
             ICustomerActivityService customerActivityService,
             SeoSettings seoSettings,
             IUrlRecordService urlRecordService
            )
        {
            _apiHelper = apiHelper;
            _workContext = workContext;
            _appSettings = appSettings;
            _customerService = customerService;
            _localizationService = localizationService;
            _genericAttributeService = genericAttributeService;
            _customerActivityService = customerActivityService;
            _seoSettings = seoSettings;
            _urlRecordService = urlRecordService;
        }

        #endregion


        [HttpPost]
        public async Task<IActionResult> RequestLoginCode(RequestLoginCodeAM body)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (await _customerService.IsRegisteredAsync(currentCustomer))
                return Json(InvokeUserLoggedIn<OneTimeCodeAM>());


            var response = await _apiHelper.RestSharpAsync<OneTimeCodeAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                "/Account/RequestLoginCode", HttpMethod.Post, body);

            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> RequestRegisterCode(RequestRegisterCodeAM body)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (await _customerService.IsRegisteredAsync(currentCustomer))
                return Json(InvokeUserLoggedIn<OneTimeCodeAM>());

            var response = await _apiHelper.RestSharpAsync<OneTimeCodeAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                "/Account/RequestRegisterCode", HttpMethod.Post, body);

            return Json(response);
        }
        [HttpPost]
        public async Task<IActionResult> RequestPhoneNumberChange(RequestPhoneNumberChangeAM body)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage",true);

            var response = await _apiHelper.RestSharpAsync<OneTimeCodeAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                "/Account/RequestPhoneNumberChange", HttpMethod.Post, body);

            return Json(response);
        }
        [HttpPost]
        public async Task<IActionResult> RequestEmailChange(RequestChangeEmailAM body)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var response = await _apiHelper.RestSharpAsync<string>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                "/Profile/RequestEmailChange", HttpMethod.Post, body);

            //token created 
            if (response.Success)
            {
                response.Result = await _localizationService.GetResourceAsync("Profile.EmailUpdated");
            }
                return Json(response);
        }
        [HttpPost]
        public async Task<IActionResult> VerifyLoginCode(VerifyloginCodeAM body, string redirectUrl)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (await _customerService.IsRegisteredAsync(currentCustomer))
                return Json(InvokeUserLoggedIn<ApplicationTokenAM>());

            body.IncludeProfile = true;
            var response = await _apiHelper.RestSharpAsync<ApplicationTokenAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
            "/Account/VerifyLoginCode", HttpMethod.Post, body);


            var result = new BaseResponseModel<object>();

            //token created 
            if (response.Success)
            {
                var customer = await _customerService.GetCustomerByUsernameAsync(response.Result.UserProfile.Id.ToString()) ?? await _workContext.GetCurrentCustomerAsync();
                await _apiHelper.SyncCustomerAsync(customer, response.Result.UserProfile, true);
                await _apiHelper.SetTokensAsync(customer, response.Result);

                result.Message = "Success";
                result.Success = true;

            }
            else
            {
                result.Success = false;
                result.Message = response.Message;
                return Json(result);

            }

            if (string.IsNullOrWhiteSpace(redirectUrl))
                result.RedirectUrl = Url.RouteUrl("HomePage");
            else
                result.RedirectUrl = redirectUrl;

            return Json(result);

        }

        [HttpPost]
        public async Task<IActionResult> VerifyPhoneNumberChange(VerifyPhoneNumberChangeAM body, string redirectUrl)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var response = await _apiHelper.RestSharpAsync<ApplicationTokenAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
            "/Account/VerifyPhoneNumberChange", HttpMethod.Post, body);

            //token created 
            if (response.Success)
            {
                response.RedirectUrl = redirectUrl;

            }
  
            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyRegisterCode(VerifyRegisterCodeAM body, string redirectUrl)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (await _customerService.IsRegisteredAsync(currentCustomer))
                return Json(InvokeUserLoggedIn<ApplicationTokenAM>());

            body.IncludeProfile = true;
            var response = await _apiHelper.RestSharpAsync<ApplicationTokenAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
            "/Account/VerifyRegisterCode", HttpMethod.Post, body);
            var result = new BaseResponseModel<object>();

            //token created 
            if (response.Success)
            {
                var customer = await _customerService.GetCustomerByUsernameAsync(response.Result.UserProfile.Id.ToString()) ?? await _workContext.GetCurrentCustomerAsync();
                await _apiHelper.SyncCustomerAsync(customer, response.Result.UserProfile, true);
                await _apiHelper.SetTokensAsync(customer, response.Result);

                result.Message = "Success";
                result.Success = true;

            }
            else
            {
                result.Success = false;
                result.Message = response.Message;
                return Json(result);

            }

            if (string.IsNullOrWhiteSpace(redirectUrl))
                result.RedirectUrl = Url.RouteUrl("HomePage");
            else
                result.RedirectUrl = redirectUrl;
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> Login(RequestLoginAM body, string redirectUrl)
        {

            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (await _customerService.IsRegisteredAsync(currentCustomer))
                return Json(InvokeUserLoggedIn<ApplicationTokenAM>());

            body.IncludeProfile = true;
            var response = await _apiHelper.RestSharpAsync<ApplicationTokenAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                "/Account/Login", HttpMethod.Post, body);

            var result = new BaseResponseModel<object>();

            //token created 
            if (response.Success)
            {
                var customer = await _customerService.GetCustomerByUsernameAsync(response.Result.UserProfile.Id.ToString()) ?? await _workContext.GetCurrentCustomerAsync();
                await _apiHelper.SyncCustomerAsync(customer, response.Result.UserProfile, true);
                await _apiHelper.SetTokensAsync(customer, response.Result);

                result.Message = "Success";
                result.Success = true;

                if (string.IsNullOrWhiteSpace(redirectUrl))
                    result.RedirectUrl = Url.RouteUrl("HomePage");
                else
                    result.RedirectUrl = redirectUrl;

                return Json(result);

            }
            else
            {
                result.Success = false;
                result.Message = response.Message;
                return Json(result);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Logout(string returnUrl)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(customer))
                return RedirectToRoute("HomePage");

            if (_workContext.OriginalCustomerIfImpersonated != null)
            {
                await _apiHelper.LogOutCustomerAsync(customer);

                //redirect back to customer details page (admin area)
                return RedirectToAction("Edit", "Customer", new { id = customer.Id, area = AreaNames.ADMIN });
            }

            var accessToken = await _genericAttributeService.GetAttributeAsync<string>(customer, nameof(ApplicationTokenAM.AccessToken));
            var refreshToken = await _genericAttributeService.GetAttributeAsync<string>(customer, nameof(ApplicationTokenAM.RefreshToken));

            var body = new LogoutAM()
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                IgnoreDeviceNotFound = false,
            };

            var response = await _apiHelper.RestSharpAsync<LogoutAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                "/Account/Logout", HttpMethod.Post, body);

            await _apiHelper.LogOutCustomerAsync(customer);

            if (string.IsNullOrWhiteSpace(returnUrl))
                return RedirectToRoute("HomePage");
            else
                return Redirect(returnUrl);

        
        }

        [HttpPost]
        public async Task<IActionResult> RequestResetPasswordCode(RequestResetPasswordAM body)
        {
            var response = await _apiHelper.RestSharpAsync<OneTimeCodeAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                "/Account/RequestResetPasswordCode", HttpMethod.Post, body);

            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyResetPasswordCode(VerifyResetPasswordAM body)
        {

            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                "/Account/VerifyResetPasswordCode", HttpMethod.Post, body);

            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordAM body)
        {
            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                "/Account/ChangePassword", HttpMethod.Post, body);

            return Json(response);
        }

        [HttpGet]
        public async Task<IActionResult> Sessions()
        {
            var response = await _apiHelper.RestSharpAsync<List<UserSessionAM>>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                "/Account/Sessions", HttpMethod.Get);

            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> RequestDelete()
        {
            var response = await _apiHelper.RestSharpAsync<OneTimeCodeAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                          "/Account/RequestDelete", HttpMethod.Post);
            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyDelete(VerifyCodeAM body)
        {

            var response = await _apiHelper.RestSharpAsync<OneTimeCodeAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                          "/Account/VerifyDelete", HttpMethod.Post, body);
            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> SetupProfile(UserProfileAM body)
        {
            var response = await _apiHelper.RestSharpAsync<OneTimeCodeAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                          "/Account/SetupProfile", HttpMethod.Post, body);

            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> AcceptTerms()
        {
            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                           "/Account/AcceptTerms", HttpMethod.Post);
            return Json(response);
        }


        [HttpGet]
        public IActionResult PrivacyAndSecurity()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Balance()
        {
            var model = new BalanceModel();

            var wallet = await _apiHelper.RestSharpAsync<WalletAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
           $"/Wallet", HttpMethod.Get);

            var settings = await _apiHelper.RestSharpAsync<AppSettingAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/AppSettings", HttpMethod.Get, IsCached: true);

            if (wallet.Success && settings.Success)
            {
                var total = (wallet.Result.PointBalance * settings.Result.PointToAedConversionRate) + wallet.Result.WalletBalance;
                var pointBalance = wallet.Result.PointBalance * settings.Result.PointToAedConversionRate;
                model.AvailablePoints = wallet.Result.PointBalance;
                model.WalletBalance = await wallet.Result.WalletBalance.RenderPriceAsync();
                model.TotalAssets = await total.RenderPriceAsync();
                model.PointBalance = await pointBalance.RenderPriceAsync();
                model.Success = wallet.Success;
            }
            else
            { 
            model.Success=false;
            }
            var userDiscount = await _apiHelper.RestSharpAsync<List<UserDiscountAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
                    $"/Promotion/Discounts", HttpMethod.Get);

                model.UserDiscount.Result = userDiscount.Result;
                model.UserDiscount.Message = userDiscount.Message;
                model.UserDiscount.Success = userDiscount.Success;



            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> RedeemGiftCard(PromotionCodeAM body)
        {

            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriCore,
             $"/Promotion/RedeemGiftCard", HttpMethod.Post, body);

            var model = new BaseFrontResponseModel<object>()
            {
                Message = response.Message,
                Result = response.Result,
                Success = response.Success,
            };
            return Json(model);

        }

        [HttpPost]
        public async Task<IActionResult> ApplyLogTypeAttr(string _src, string _ref)
        {
          await _apiHelper.SetCurrentSrcRefAsync(_src,_ref);

            return Json(new BaseResponseModel<object>()
            {
                Success = true
            });

        }
    }
}
