using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Services.Localization;
using DoJoin.Services.Messages;
using DoJoin.Services.Orders;
using DoJoin.Web.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Web.Extend.Controllers
{
    public class PaymentsController : BaseApiController
    {
        protected readonly IGenericAttributeService _genericAttributeService;
        protected readonly IWorkContext _workContext;
        protected readonly ICustomerService _customerService;
        protected readonly IApiHelper _apiHelper;
        protected readonly AppSettings _appSettings;
        protected readonly INotificationService  _notificationService;
        protected readonly ILocalizationService  _localizationService;

        public PaymentsController(
            IGenericAttributeService genericAttributeService,
            IWorkContext workContext,
            ICustomerService customerService,
            IApiHelper apiHelper,
            AppSettings appSettings,
             INotificationService notificationService,
             ILocalizationService localizationService
            )
        {
            _genericAttributeService = genericAttributeService;
            _workContext = workContext;
            _customerService = customerService;
            _apiHelper = apiHelper;
            _appSettings = appSettings;
            _notificationService = notificationService;
            _localizationService = localizationService;
        }

        [HttpGet]
        public async Task<IActionResult> PaymentSuccessful(string tap_id)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();

            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var orderId = await _genericAttributeService.GetAttributeAsync<int>(currentCustomer, DoJoinCustomerDefaults.LastOrderId);
            var delayTime =  await _genericAttributeService.GetAttributeAsync<int>(currentCustomer, DoJoinCustomerDefaults.WaitingDelayForConfirm);

            if (orderId > 0)
            {
                //reset delay
                await _genericAttributeService.SaveAttributeAsync<int>(currentCustomer, DoJoinCustomerDefaults.WaitingDelayForConfirm, 0);

                var t = Task.Run(async delegate
                {
                    await Task.Delay(delayTime*1000);
                    return 42;
                });
                t.Wait();

                var response = await _apiHelper.RestSharpAsync<OrderAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
                                        $"/Orders/{orderId}", HttpMethod.Get);

                if (!response.Success || response.Result == null)
                {
                    return RedirectToRoute("HomePage");
                }

                if (response.Result.Status == OrderStatus.Success)
                {
                    var msg = $"<strong>{await _localizationService.GetResourceAsync("page.payment.PaymentSuccessfulTitle")}</strong>, {await _localizationService.GetResourceAsync("page.payment.PaymentSuccess.description")}";
                    _notificationService.SuccessNotification(msg);
                    return RedirectToRoute("OrderDetails", new { orderId = orderId });
                }
                else
                {
                    return RedirectToRoute("PaymentFailed");

                }
            }
            else
            {
                return RedirectToRoute("Order");

            }


        }

        [HttpGet]
        public IActionResult PaymentFailed()
        {
            return View();
        }
    }

}