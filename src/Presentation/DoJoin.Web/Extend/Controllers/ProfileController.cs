using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Core.Events;
using DoJoin.Services;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Services.Extend.Models.Core.Vendor;
using DoJoin.Services.Extend.Models.Identity.Account;
using DoJoin.Services.Extend.Models.Identity.B2B;
using DoJoin.Services.Extend.Models.Notif;
using DoJoin.Services.Helpers;
using DoJoin.Services.Localization;
using DoJoin.Services.Logging;
using DoJoin.Services.Messages;
using DoJoin.Services.Security;
using DoJoin.Web.Controllers;
using DoJoin.Web.Extend.Factories;
using DoJoin.Web.Extend.Infrastructure;
using DoJoin.Web.Extend.Infrastructure.Mapper;
using DoJoin.Web.Extend.Models.Account;
using DoJoin.Web.Extend.Models.Profile;
using DoJoin.Web.Extend.Models.Vendor;
using DoJoin.Web.Framework.Models.Extensions;
using DoJoin.Web.Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;
using ILogger = DoJoin.Services.Logging.ILogger;
namespace DoJoin.Web.Extend.Controllers
{
    [AutoValidateAntiforgeryToken]

    public class ProfileController : BaseApiController
    {
        #region Fields

        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected readonly IWorkContext _workContext;
        protected readonly AppSettings _appSettings;
        protected readonly IUserAgentHelper _userAgentHelper;
        protected readonly ICustomerService _customerService;
        protected readonly ILocalizationService _localizationService;
        protected readonly IGenericAttributeService _genericAttributeService;
        protected readonly IEventPublisher _eventPublisher;
        protected readonly ICustomerRegistrationService _customerRegistrationService;
        protected readonly IEncryptionService _encryptionService;
        protected readonly ICustomerActivityService _customerActivityService;
        protected readonly IProfileModelFactory _profileModelFactory;
        protected readonly INotificationService _notificationService;

        #endregion

        #region Ctor

        public ProfileController(
            IApiHelper apiHelper,
            ILogger logger,
            IWorkContext workContext,
            AppSettings appSettings,
            IUserAgentHelper userAgentHelper,
             ICustomerService customerService,
             ILocalizationService localizationService,
             IGenericAttributeService genericAttributeService,
             IEventPublisher eventPublisher,
             ICustomerRegistrationService customerRegistrationService,
             IEncryptionService encryptionService,
             ICustomerActivityService customerActivityService,
             IProfileModelFactory profileModelFactory,
            INotificationService notificationService
            )
        {
            _apiHelper = apiHelper;
            _logger = logger;
            _workContext = workContext;
            _appSettings = appSettings;
            _userAgentHelper = userAgentHelper;
            _customerService = customerService;
            _localizationService = localizationService;
            _genericAttributeService = genericAttributeService;
            _eventPublisher = eventPublisher;
            _customerRegistrationService = customerRegistrationService;
            _encryptionService = encryptionService;
            _customerActivityService = customerActivityService;
            _profileModelFactory = profileModelFactory;
            _notificationService = notificationService;
        }

        #endregion

        public async Task<bool> IsVendorAsync()
        {
            var response = await _apiHelper.RestSharpAsync<UserProfileAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
              $"/Profile", HttpMethod.Get);
            if (response.Result != null && response.Success != false)
            {
                return response.Result.IsVendor;
            }
            return false;
        }
        protected virtual async Task<string> PrepareBusinessCommandAsync(BusinessSearchModel command)
        {
            try
            {
        


                var queryString = System.Web.HttpUtility.ParseQueryString(string.Empty);
                if (command.SelectedOrderItemStatusIds.Any())
                    foreach(var orderItemStatusId in command.SelectedOrderItemStatusIds)
                        queryString.Add("orderItemStatus", orderItemStatusId.ToString());

                if (command.OrderNumber>0)
                queryString.Add("orderNumber", command.OrderNumber.ToString()); 
                
                if (command.ActivityId>0)
                queryString.Add("activityId", command.ActivityId.ToString());

                queryString.Add("sortColumn", command.SortColumn);

                if (!string.IsNullOrWhiteSpace(command.Date))
                {
                    (string from, string to) = CommonHelpers.ToDoubleValues(command.Date.Replace(" - ", ","));

                    queryString.Add("From", from);
                    queryString.Add("To", to);

                }
                if (!string.IsNullOrWhiteSpace(command.ScheduleDate))
                {
                    (string scheduleFrom, string scheduleTo) = CommonHelpers.ToDoubleValues(command.ScheduleDate.Replace(" - ", ","));
                    queryString.Add("scheduleFrom", scheduleFrom);
                    queryString.Add("scheduleTo", scheduleTo);

                }

                queryString.Add("sortDesc", command.SortDesc.ToString());
                queryString.Add("Page", command.Page.ToString());
                queryString.Add("PageSize", command.PageSize.ToString());


                return queryString.ToString();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Exception on PrepareExploreActivitiesCommand command: {JsonSerializer.Serialize(command)}", ex);
                return "";
            }
        }

        [HttpGet]
        [CheckLanguageSeoCode(ignore:true)]
        public async Task<IActionResult> Country(bool isCached = true,string code = "")
        {
            var model = new List<CountryModel>();
            var workContext = await _workContext.GetCurrentCustomerAsync();

            var response = await _apiHelper.RestSharpAsync<List<CountryAM>>(_appSettings.Get<ApiConfig>().BaseUriIdentity, "/Country", HttpMethod.Get, IsCached: isCached);

            if (!response.Success)
                return Json(model);

            foreach (var item in response.Result)
            {
                var newModel = item.ToModel<CountryModel>();
                var targetCode = workContext.County;

                if (!string.IsNullOrEmpty(code))
                {
                    if (item.PhoneCode.Equals(code, StringComparison.OrdinalIgnoreCase))
                        newModel.IsPreSelected = true;
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(targetCode))
                        if (item.TwoLetterCode.Equals(targetCode, StringComparison.OrdinalIgnoreCase))
                            newModel.IsPreSelected = true;
                }


                model.Add(newModel);
            }
            return Json(model);
        }
        public async Task<IActionResult> Index()
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var model = new ProfileModel();
            model.FirstName = currentCustomer.FirstName;
            model.LastName = currentCustomer.LastName;
            model.Birthdate = currentCustomer.DateOfBirth;
            model.PhoneNumber = currentCustomer.Phone;
            model.AvatarUrl = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, nameof(ApplicationTokenAM.UserProfile.Avatar));
            model.CountryPhoneCode = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, nameof(ApplicationTokenAM.UserProfile.CountryPhoneCode));
            model.IsDefaultAvatar = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, nameof(ApplicationTokenAM.UserProfile.IsDefaultAvatar));

            model.VerifiedEmail = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, nameof(ApplicationTokenAM.UserProfile.VerifiedEmail));
            model.UnverifiedEmail = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, nameof(ApplicationTokenAM.UserProfile.UnverifiedEmail));

            var gender = await _genericAttributeService.GetAttributeAsync<GenderEnum?>(currentCustomer, nameof(ApplicationTokenAM.UserProfile.Gender));
            model.Gender = gender.HasValue ? (int)gender : 0;
            model.FullName = await _profileModelFactory.GetCustomerFullNameAsync(currentCustomer);

            return View(model);
        }  
        public async Task<IActionResult> VerificationFailed()
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

             _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("profile.VerificationFailed"));
            return RedirectToAction("Index");
        }
        [HttpPut]
        public async Task<IActionResult> Index(ProfileModel body)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            if (!string.IsNullOrWhiteSpace(body.UnverifiedEmail))
            {
                var requestChangeEmailBody = new RequestChangeEmailAM();
                requestChangeEmailBody.Email = body.UnverifiedEmail;
                 await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriIdentity, "/Profile/RequestEmailChange", HttpMethod.Post, requestChangeEmailBody, IsCached: false);
            }

            var response = await _apiHelper.RestSharpAsync<UserProfileAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity, "/Profile", HttpMethod.Put, body);
            if (!string.IsNullOrWhiteSpace(body.RedirectToUrl) && response.Success)
                response.RedirectUrl = body.RedirectToUrl;
            return Json(response);
        }

        [HttpPut]
        public async Task<IActionResult> B2B(B2BCompleteProfileAM body, bool isCached = false)
        {
            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriIdentity, "/Profile/B2B", HttpMethod.Put, body, IsCached: isCached);
            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> RequestEmailChange(RequestChangeEmailAM body, bool isCached = false)
        {
            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriIdentity, "/Profile/RequestEmailChange", HttpMethod.Post, body, IsCached: isCached);
            return Json(response);
        }

        [HttpPut]
        public async Task<IActionResult> UploadAvatar()
        {
            try
            {

                var avatarFile = Request.Form.Files["uploadedFile"];
                var cdnResponse = await _apiHelper.RestSharpAsync<string>(_appSettings.Get<ApiConfig>().BaseUriCdn, "/File/Image", HttpMethod.Post, file: new List<IFormFile> { avatarFile });

                if (!cdnResponse.Success || cdnResponse.Result == null)
                {
                    cdnResponse.Success = false;
                    cdnResponse.Message = await _localizationService.GetResourceAsync("Common.ServerError");
                    return Json(cdnResponse);
                }

                var body = new AvatarAM();
                body.AvatarUrl = cdnResponse.Result;
                var avatarResponse = await _apiHelper.RestSharpAsync<string>(_appSettings.Get<ApiConfig>().BaseUriIdentity, "/Profile/Avatar", HttpMethod.Put, body);


                if (!avatarResponse.Success || avatarResponse.Result == null)
                {
                    avatarResponse.Success = false;
                    avatarResponse.Message = await _localizationService.GetResourceAsync("Common.ServerError");
                    return Json(avatarResponse);
                }

                return Json(avatarResponse);
            }
            catch
            {
                return Json(new BaseResponseModel<object>()
                {
                    Success = false,
                    Message = await _localizationService.GetResourceAsync("Common.ServerError")
                });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Avatar()
        {
            var response = await _apiHelper.RestSharpAsync<string>(_appSettings.Get<ApiConfig>().BaseUriIdentity, "/Profile/Avatar", HttpMethod.Delete);

            if (!response.Success)
            {
                response.Success = false;
                response.Message = await _localizationService.GetResourceAsync("Common.ServerError");
                return Json(response);
            }

            response.RedirectUrl = Url.RouteUrl("Profile");
            return Json(response);
        }


        [HttpGet]
        public async Task<IActionResult> TabbyInfo(bool isCached = false)
        {
            var response = await _apiHelper.RestSharpAsync<TabbyInfoAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity, "/Profile/TabbyInfo", HttpMethod.Get, IsCached: isCached);


            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> TabbyInfo(TabbyInfoAM body, bool isCached = false)
        {
            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriIdentity, "/Profile/TabbyInfo", HttpMethod.Get, body, IsCached: isCached);
            return Json(response);
        }

        //notifications
        [HttpGet]
        public async Task<IActionResult> Notifications(int Page = 0, int PageSize = int.MaxValue, bool isCached = false)
        {
            var response = await _apiHelper.RestSharpAsync<List<NotificationAM>>(_appSettings.Get<ApiConfig>().BaseUriNotif, $"/Notifications?page={Page}&pagesize={PageSize}", HttpMethod.Get, IsCached: isCached);
            return Json(response);
        }

        [HttpGet]
        public async Task<IActionResult> UnreadCount(bool isCached = false)
        {
            var response = await _apiHelper.RestSharpAsync<int>(_appSettings.Get<ApiConfig>().BaseUriNotif, $"/UnreadCount", HttpMethod.Get, IsCached: isCached);
            return Json(response);
        }

        [HttpGet]
        public async Task<IActionResult> Business()
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);
            if (!await IsVendorAsync())
                return await RedirectToRouteAsync("HomePage", true);

            var model = new BusinessSearchModel();

            //prepare vendor activities
            var vendorActivitiyList = await _apiHelper.RestSharpAsync<Dictionary<string,string>>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Vendor/Activities", HttpMethod.Get);
            if (vendorActivitiyList.Success && vendorActivitiyList.Result != null)
                foreach(var activity in vendorActivitiyList.Result)
                model.VendorActivitiyList.Add(new SelectListItem()
                {
                    Text = activity.Value,
                    Value = activity.Key,
                });

            model.VendorActivitiyList.Add(new SelectListItem()
            {
                Text = await _localizationService.GetResourceAsync("common.all"),
                Value = "0",
                Selected=true
            });

            //model.SelectedOrderItemStatusIds.Add((int)OrderItemStatus.Completed);

            var orderItems = await ((OrderItemStatus)4).ToSelectListAsync();
            model.AvailableOrderItemStatus = orderItems.Select(x => new SelectListItem() { Text = x.Text, Value = x.Value }).ToList();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> VendorOrders(BusinessSearchModel searchModel)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);
            if (!await IsVendorAsync())
                return await RedirectToRouteAsync("HomePage", true);

            var urlQuery =await PrepareBusinessCommandAsync(searchModel);

            var response = await _apiHelper.RestSharpAsync<VendorOrderItemListAM>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Vendor/Orders?{urlQuery}", HttpMethod.Get);
            var responseResult= new List<VendorOrderItemAM>();

            if (response.Success || response.Result != null)
            {
                responseResult = response.Result.List;
            }

            //get online customers
            var businessOrdress = new PagedList<VendorOrderItemAM>(responseResult, searchModel.Page - 1, searchModel.PageSize, responseResult.Any()?response.Result.TotalCount:0);


            //prepare list model
            var model = await new BusinessListModel().PrepareToGridAsync(searchModel, businessOrdress, () =>
            {
                return businessOrdress.SelectAwait(async vendorOrder =>
                {
                    //fill in model values from the entity
                    var orderModel = vendorOrder.ToModel<BusinessOrderModel>();
                    var unitText = "";
                    if(vendorOrder.Units.Any())
                    {
                        foreach(var unit in vendorOrder.Units)
                        {
                            unitText = $"{unit.Quantity} {unit.Name} ,{unitText}";
                        }
                    }

                    orderModel.Unit = unitText;
                    orderModel.CreationTime = $"{vendorOrder.CreationTime.GetTimeWithTimeZone(vendorOrder.TimeZone, Const.DateTimeFormatThree)} {vendorOrder.CreationTime.GetTimeWithTimeZone(vendorOrder.TimeZone, Const.TimeFormatThree)}";
                    orderModel.ScheduleTime = $"{vendorOrder.Start.GetTimeWithTimeZone(vendorOrder.TimeZone, Const.DateTimeFormatThree)} {vendorOrder.Start.GetTimeWithTimeZone(vendorOrder.TimeZone, Const.TimeFormatThree)}";
                    orderModel.OrderStatusId= (int)vendorOrder.Status;
                    return orderModel;
                });
            });


            return Json(model);
        }

        [HttpGet]
        public async Task<IActionResult> VendorOrder(int Id)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            if (!await IsVendorAsync())
                return await RedirectToRouteAsync("HomePage", true);

            var searchModel = new BusinessSearchModel();
            searchModel.OrderNumber = Id;
            var urlQuery =await PrepareBusinessCommandAsync(searchModel);

            var response = await _apiHelper.RestSharpAsync<VendorOrderItemListAM>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Vendor/Orders?{urlQuery}", HttpMethod.Get);

            var responseResult = new VendorOrderItemAM();

            if (!response.Success || response.Result == null)
                return RedirectToRoute("Business");


            if (!response.Result.List.Any())
                return RedirectToRoute("Business");

            responseResult = response.Result.List.FirstOrDefault();

            //fill in model values from the entity
            var orderModel = responseResult.ToModel<BusinessOrderModel>();
                    var unitText = "";

                    if(responseResult.Units.Any())
                    {
                        foreach(var unit in responseResult.Units)
                        {
                            unitText = unitText + $"{unit.Quantity} {unit.Name} ";
                        }
                    }

                    orderModel.Unit = unitText;
                    orderModel.CreationTime = $"{responseResult.CreationTime.GetTimeWithTimeZone(responseResult.TimeZone, Const.DateTimeFormatThree)} {responseResult.CreationTime.GetTimeWithTimeZone(responseResult.TimeZone, Const.TimeFormatOne)}";
                    orderModel.ScheduleTime = $"{responseResult.Start.GetTimeWithTimeZone(responseResult.TimeZone, Const.DateTimeFormatThree)} {responseResult.Start.GetTimeWithTimeZone(responseResult.TimeZone, Const.TimeFormatOne)}";
                    orderModel.OrderStatusId = (int)responseResult.Status;



            return View(orderModel);
        }
        [HttpGet]
        public async Task<IActionResult> ReservationCode(string reservationCode)

        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);
            if (!await IsVendorAsync())
                return await RedirectToRouteAsync("HomePage", true);

            var model = new VendorOrderItemModel();

            if (!string.IsNullOrWhiteSpace(reservationCode))
            {
                var response = await _apiHelper.RestSharpAsync<VendorOrderItemAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
                $"/Vendor/Orders/{reservationCode}", HttpMethod.Get);

                model.Result = response.Result;
                model.Message = response.Message;
                model.Success = response.Success;
                if (response != null && response.Success != false)
                {
                    return Json(await RenderPartialViewToStringAsync("_VendorOrderWithReservationCode", model));
                }
                return Json(response);
            }
            return Json(model);
        }
        [HttpPost]
        public async Task<IActionResult> CompleteReservation(string reservationCode)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);
            if (!await IsVendorAsync())
                return await RedirectToRouteAsync("HomePage", true);

            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriCore,
        $"/Vendor/Orders/{reservationCode}/Complete", HttpMethod.Post);

            return Json(response);
        }

        [HttpGet]
        public IActionResult BecomeVendor()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }


    }
}
