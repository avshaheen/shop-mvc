using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core.Cart;
using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Services.Extend.Models.Core.Promotion;
using DoJoin.Services.Extend.Models.Core.Refunds;
using DoJoin.Services.Extend.Models.Core.Reviews;
using DoJoin.Services.Localization;
using DoJoin.Web.Controllers;
using DoJoin.Web.Extend.Factories;
using DoJoin.Web.Extend.Models;
using DoJoin.Web.Extend.Models.Order;
using DoJoin.Web.Extend.Models.Refund;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using ILogger = DoJoin.Services.Logging.ILogger;

namespace DoJoin.Web.Extend.Controllers
{
    [AutoValidateAntiforgeryToken]

    public class OrdersController : BaseApiController
    {
        #region Fields
        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        protected readonly ICustomerService _customerService;
        protected readonly IOrderModelFactory _orderModelFactory;
        protected readonly IWorkContext _workContext;
        #endregion

        #region Ctor
        public OrdersController(IApiHelper apiHelper,
            ILogger logger,
            AppSettings appSettings,
             ILocalizationService localizationService,
             ICustomerService customerService,
             IOrderModelFactory orderModelFactory,
             IWorkContext workContext)
        {
            _apiHelper = apiHelper;
            _logger = logger;
            _appSettings = appSettings;
            _customerService = customerService;
            _localizationService = localizationService;
            _orderModelFactory = orderModelFactory;
            _workContext = workContext;
        }
        #endregion

        #region Utilities
        protected virtual async Task<string> PrepareOrderCommandAsync(OrderCommand command)
        {
            try
            {
                var queryString = System.Web.HttpUtility.ParseQueryString(string.Empty);

                queryString.Add("orderStatuses", command.OrderStatuses.ToString());
                queryString.Add("Page", command.PageIndex > 0 ? command.PageIndex.ToString() : null);
                queryString.Add("PageSize", command.PageSize > 0 ? command.PageSize.ToString() : null);


                return queryString.ToString();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Exception on PrepareExploreActivitiesCommand command: {JsonSerializer.Serialize(command)}", ex);
                return "";
            }
        }
        protected virtual double CalculateCartItemTotalPrice(List<CartItemAM> cartItems)
        {
            double total = 0;

            if (cartItems != null)
            {
                foreach (var item in cartItems)
                {
                    foreach (var unit in item.Units)
                    {
                        total += unit.Quantity * unit.FinalPrice;
                    }
                    foreach (var option in item.Options)
                    {
                        total += option.Price * option.Quantity;
                    }
                }
            }
            return total;
        }
        protected virtual async Task<string> PrepareRefundsCommandAsync(RefundCommand command)
        {
            try
            {
                var queryString = System.Web.HttpUtility.ParseQueryString(string.Empty);

                queryString.Add("orderId", command.OrderId > 0 ? command.OrderId.ToString() : null);
                queryString.Add("reservationCode", command.ReservationCode);
                queryString.Add("Page", command.PageIndex > 0 ? command.PageIndex.ToString() : null);
                queryString.Add("PageSize", command.PageSize > 0 ? command.PageSize.ToString() : null);


                return queryString.ToString();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Exception on PrepareExploreActivitiesCommand command: {JsonSerializer.Serialize(command)}", ex);
                return "";
            }
        }

        #endregion

        #region Actions

        [HttpGet]
        public async Task<IActionResult> Order(OrderCommand command, bool jsonResult = false)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var model = new OrderModel();

            var urlQuery = await PrepareOrderCommandAsync(command);

            //prepare order
            var orderResponse = await _apiHelper.RestSharpAsync<List<OrderAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
              $"/Orders?{urlQuery}", HttpMethod.Get);

            model.Order.Result = orderResponse.Result;
            model.Order.Success = orderResponse.Success;
            model.Order.Message = orderResponse.Message;

            var cartResponse = await _apiHelper.RestSharpAsync<List<CartItemAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
                $"/Cart/Items", HttpMethod.Get);

            model.CartItemTotal = CalculateCartItemTotalPrice(cartResponse.Result);

            model.CartItem.Result = cartResponse.Result;
            model.CartItem.Success = cartResponse.Success;
            model.CartItem.Message = cartResponse.Message;

            var ticketResponse = await _apiHelper.RestSharpAsync<List<TicketAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
            $"/Orders/Tickets", HttpMethod.Get);

            model.Ticket.Result = ticketResponse.Result;
            model.Ticket.Success = ticketResponse.Success;
            model.Ticket.Message = ticketResponse.Message;

            return (jsonResult) ? Json(model) : View(model);

        }

        [HttpGet]
        public async Task<IActionResult> YourOrders()
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var orders = await _apiHelper.RestSharpAsync<List<OrderAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
              $"/Orders?orderStatuses=1&orderStatuses=2&orderStatuses=4", HttpMethod.Get);

            var model = new YourOrderModel()
            {
                Success = orders.Success,
                Result = orders.Result,
                Message = orders.Message
            };

            return View(model);

        }

        [HttpGet]
        public async Task<IActionResult> OrderDetails(int orderId)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var model = new OrderDetailModel();
            var response = await _apiHelper.RestSharpAsync<OrderAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
            $"/Orders/{orderId}", HttpMethod.Get);
            model.Result = response.Result;
            model.Success = response.Success;
            model.Message = response.Message;
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> TicketDetails(int orderItemId)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var response = await _apiHelper.RestSharpAsync<OrderItemDetailAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
            $"/Orders/Items/{orderItemId}", HttpMethod.Get);
            var model = await _orderModelFactory.PrepareOrderItemDetailModelFactoryAsync(response, new OrderItemDetailModel());
          

            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> TicketPDF(int orderItemId)
        {
            var ticketPdf = await _apiHelper.RestSharpAsync<byte[]>(_appSettings.Get<ApiConfig>().BaseUriCore,
          $"/Orders/Items/{orderItemId}/DownloadTicket", HttpMethod.Get, responseIsFile: true);

            if (ticketPdf != null && ticketPdf.Success != false)
            {
                return File(ticketPdf.Result, "application/pdf");
            }
            return Ok();
        }

            [HttpPost]
        public async Task<IActionResult> Order([FromBody] NewOrderAM body)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var requestBody = Newtonsoft.Json.JsonConvert.SerializeObject(body);

            var response = await _apiHelper.RestSharpAsync<ResponseOrderAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
                "/Orders", HttpMethod.Post, requestBody);

            var model = new BaseFrontResponseModel<ResponseOrderAM>()
            {
                Message = response.Message,
                Result = response.Result,
                Success = response.Success,
            };
            return Json(model);
        }

        [HttpGet]
        public async Task<IActionResult> OrderLastPending()
        {

            var response = await _apiHelper.RestSharpAsync<LastPendingOrderAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
             $"/Orders", HttpMethod.Get);

            var model = await _orderModelFactory.PrepareOrderLastPendingModelFactoryAsync(response, new LastPendingOrderModel());

            return View(model);

        }
        [HttpGet]
        public async Task<IActionResult> OrderItemDetail(int orderItemId)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var response = await _apiHelper.RestSharpAsync<OrderItemDetailAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
             $"/Orders/Items/{orderItemId}", HttpMethod.Get);
            var model = await _orderModelFactory.PrepareOrderItemDetailModelFactoryAsync(response, new OrderItemDetailModel());
            return View(model);

        }


        [HttpGet]
        public async Task<IActionResult> OrderDownloadInvoice(int orderId)
        {
            var response = await _apiHelper.RestSharpAsync<byte[]>(_appSettings.Get<ApiConfig>().BaseUriCore,
                $"/Orders/{orderId}/DownloadInvoice", HttpMethod.Get,responseIsFile:true);

            if (response != null && response.Success != false)
            {
                return File(response.Result, "application/pdf");
            }
            return Ok();
        }
        [HttpGet]
        public async Task<IActionResult> OrderDownloadTicket(int orderItemsId)
        {
            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriCore,
                $"/Orders/Items/{orderItemsId}/DownloadTicket", HttpMethod.Get);

            var model = new BaseFrontResponseModel<object>()
            {
                Message = response.Message,
                Result = response.Result,
                Success = response.Success,
            };

            return PartialView(model);
        }


        [HttpPost]
        public async Task<IActionResult> AddReview(NewReviewAM review)
        {
            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriCore,
                        $"/Reviews", HttpMethod.Post, review);

            return Json(response);
        }

        [HttpGet]
        public async Task<IActionResult> Refunds(RefundCommand command)
        {
            var urlQuery = await PrepareRefundsCommandAsync(command);
            var response = await _apiHelper.RestSharpAsync<List<RefundRequestAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
             $"/Refunds?{urlQuery}", HttpMethod.Get);

            var model = new RefundModel()
            {
                Result = response.Result,
                Message = response.Message,
                Success = response.Success
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> RefundsInprogress()
        {

            var response = await _apiHelper.RestSharpAsync<List<UserDiscountAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
             $"/Refunds/Inprogress", HttpMethod.Get);

            var model = new BaseFrontResponseModel<List<UserDiscountAM>>()
            {
                Message = response.Message,
                Result = response.Result,
                Success = response.Success
            };
            return View(model);

        }

        [HttpGet]
        public async Task<IActionResult> RequestRefund(int orderItemId)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            if (orderItemId==0)
                return await RedirectToRouteAsync("Order", false);

            var model = new RequestRefundModel();
            model.OrderItemId = orderItemId;
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> RequestRefund(OrderRefundAM data)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            if (data == null)
                return await RedirectToRouteAsync("Order", false);

            return View();
        }
        #endregion

    }
}
