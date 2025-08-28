using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Wordprocessing;
using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Core.Domain.Customers;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core;
using DoJoin.Services.Extend.Models.Core.Cart;
using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Services.Extend.Models.Core.Payment;
using DoJoin.Services.Extend.Models.Core.Wallet;
using DoJoin.Services.Localization;
using DoJoin.Services.Messages;
using DoJoin.Web.Controllers;
using DoJoin.Web.Extend.Factories;
using DoJoin.Web.Extend.Infrastructure.Mapper;
using DoJoin.Web.Extend.Models;
using DoJoin.Web.Extend.Models.Order;
using DoJoin.Web.Framework.Controllers;
using Microsoft.AspNetCore.Mvc;
using ILogger = DoJoin.Services.Logging.ILogger;
using Newtonsoft.Json;
using DoJoin.Core.Domain.Catalog;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace DoJoin.Web.Extend.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class CartController : BaseApiController
    {
        #region Fields
        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        protected readonly ICartItemModelFactory _cartItemModelFactory;
        protected readonly IWorkContext _workContext;
        protected readonly ICustomerService _customerService;
        protected readonly IGenericAttributeService _genericAttributeService;
        protected readonly INotificationService _notificationService;
        #endregion

        #region Ctor
        public CartController(IApiHelper apiHelper,
            ILogger logger,
            AppSettings appSettings,
             ILocalizationService localizationService,
             ICartItemModelFactory cartItemModelFactory,
             IWorkContext workContext,
             ICustomerService customerService,
             IGenericAttributeService genericAttributeService,
             INotificationService notificationService
             )
        {
            _apiHelper = apiHelper;
            _logger = logger;
            _appSettings = appSettings;
            _localizationService = localizationService;
            _cartItemModelFactory = cartItemModelFactory;
            _workContext = workContext;
            _customerService = customerService;
            _genericAttributeService = genericAttributeService;
            _notificationService = notificationService;
        }
        #endregion

        #region Utilities
        protected virtual async Task ResetCheckoutAttrsAsync()
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            await _genericAttributeService.SaveAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.DiscountCode, "");
            await _genericAttributeService.SaveAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UsePoints, false);
            await _genericAttributeService.SaveAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTabby, false);
            await _genericAttributeService.SaveAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTamara, false);
            await _genericAttributeService.SaveAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseApplePay, false);
            await _genericAttributeService.SaveAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.CardId, "");
        }
        protected virtual async Task<(NewOrderAM, bool, string)> PrepareNewOrderItemsModelAsync(CheckoutModel checkoutModel, bool buyItNow)
        {

            var newOrderAM = new NewOrderAM();

            var currency = await _workContext.GetWorkingCurrencyAsync();
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();

            newOrderAM.CurrencyCode = currency.CurrencyCode;


            if (buyItNow)
            {
                var newCartAM = JsonConvert.DeserializeObject<NewCartAM>(await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.BuyItNow));

                foreach (var item in newCartAM.Items)
                {
                    var newItem = item.ToRequestBodyModel<NewOrderItemAM>();
                    newItem.ComboId = newCartAM.ComboId;
                    newOrderAM.Items.Add(newItem);
                }

            }
            else
            {
                var cartItems = await _apiHelper.RestSharpAsync<List<CartItemAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
                 $"/Cart/Items", HttpMethod.Get);

                if (!cartItems.Success || cartItems.Result == null)
                    return (newOrderAM, false, cartItems.Message);


                if (cartItems.Result.Any())
                    if (cartItems.Result.Any(i => !string.IsNullOrEmpty(i.Error)))
                        return (newOrderAM, false, cartItems.Result.FirstOrDefault().Error);


                foreach (var cartItem in cartItems.Result)
                {
                    var newOrderItem = cartItem.ToRequestBodyModel<NewOrderItemAM>();
                    newOrderAM.Items.Add(newOrderItem);
                }
            }


            newOrderAM.ApplePay = null;
            newOrderAM.DiscountCode = checkoutModel.DiscountCode;
            newOrderAM.UsePoints = checkoutModel.UsePoints;
            // newOrderAM.UseWallet = applyCheckoutModel.UseWallet;
            newOrderAM.UseApplePay = checkoutModel.UseApplePay;
            newOrderAM.UseTamara = checkoutModel.UseTamara;
            newOrderAM.CardId = checkoutModel.CardId;
            newOrderAM.UseTabby = checkoutModel.UseTabby;
            newOrderAM.ClearCart = !buyItNow;

            return (newOrderAM, true, string.Empty);

        }
        protected virtual async Task<CheckoutModel> PrepareCheckOutModelAsync(CheckoutModel model, bool buyItNow)
        {

            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            model.BuyItNow = buyItNow;


            var newOrder = await PrepareNewOrderItemsModelAsync(model, buyItNow);
            if (!newOrder.Item2)
            {
                model.Success = false;
                model.Message = newOrder.Item3;
                return model;
            }
            var srcRef = await _apiHelper.GetLatestSrcRefAsync();

            var response = await _apiHelper.RestSharpAsync<CheckoutAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
                $"/Orders/Checkout?s={srcRef.Item1}&r={srcRef.Item2}", HttpMethod.Post, newOrder.Item1);

            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = response.Message;
                await ResetCheckoutAttrsAsync();

                return model;
            }



            var wallet = await _apiHelper.RestSharpAsync<WalletAM>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Wallet", HttpMethod.Get);

            var settings = await _apiHelper.RestSharpAsync<AppSettingAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/AppSettings", HttpMethod.Get, IsCached: true);

            if (wallet.Success && settings.Success)
            {
                var total = (wallet.Result.PointBalance * settings.Result.PointToAedConversionRate) + wallet.Result.WalletBalance;
                model.PointsValue = await total.RenderPriceAsync();
                model.AvailablePoints = wallet.Result.PointBalance;

                model.TotalWalletValue = wallet.Result.WalletBalance;
                model.TotalWalletStr = await wallet.Result.WalletBalance.RenderPriceAsync();
            }

            model.CheckoutAM = response.Result;
            model.AllowPay = true;

            double totalRewards = (double)model.CheckoutAM.Items.Sum(i => i.Reward);
            var totalPointCashBack = totalRewards * settings.Result.PointToAedConversionRate;

            if (totalPointCashBack > 0)
                model.PointCashBackStr = await totalPointCashBack.RenderPriceAsync();

            model.PointCashBackValue = totalRewards;
            model.Success = true;


            //CheckOut Option
            if (model.CheckoutAM.ToBePaid > 0)
            {
                model.ShowTabbyPaymentMethod = !(model.CheckoutAM.TabbyState == TabbyState.Hide);
                model.ShowTamaraPaymentMethod = !(model.CheckoutAM.TamaraState == TabbyState.Hide);

                model.ShowDebitPaymentMethod = true;
                model.ShowApplePayPaymentMethod = true;
            }


            model.ShowDiscountBox = true;
            model.ShowUsePointBox = model.AvailablePoints > 0;

            //disable on new logic
            model.ShowUseWalletBox = false;
            //model.ShowUseWalletBox = model.TotalWalletValue > 0;


            if (!string.IsNullOrEmpty(model.CheckoutAM.DiscountCode))
            {
                model.ShowUsePointBox = false;
                model.ShowDiscountBox = false;
            }

            if (model.CheckoutAM.PaidByPoint > 0)
            {
                model.ShowDiscountBox = false;
            }

            model.ShowApplePayPaymentMethod = false;
            return model;
        }
        #endregion

        #region Actions
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var model = new CartModel();

            var srcRef = await _apiHelper.GetLatestSrcRefAsync();

            var response = await _apiHelper.RestSharpAsync<List<CartItemAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
             $"/Cart/Items?s={srcRef.Item1}&r={srcRef.Item2}", HttpMethod.Get);

            if (response.Success && response.Result != null)
            {
                model.CartItems = response.Result;
            }


            return View(model);
        }


        [HttpDelete]
        public async Task<IActionResult> CartItem(int id)
        {
            var response = await _apiHelper.RestSharpAsync<CartItemAM>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Cart/Items/{id}", HttpMethod.Delete);

            if (response.Success)
                response.RedirectUrl = Url.RouteUrl("Cart");

            return Json(response);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteCartCombo(int id)
        {
            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Cart/Combo/{id}", HttpMethod.Delete);

            if (response.Success)
                response.RedirectUrl = Url.RouteUrl("Cart");

            return Json(response);

        }


        [HttpPost]
        public async Task<IActionResult> AddToCart(NewCartAM newCart, bool buyItNow, int? activityId)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
            {
                if (activityId.HasValue)
                {
                    return Json(new BaseResponseModel<object>()
                    {
                        Success = true,
                        RedirectUrl = (await _apiHelper.GetActivitySeoSectionAsync(activityId.Value)).Url,
                    });

                }

                if (newCart.ComboId.HasValue)
                    return Json(new BaseResponseModel<object>()
                    {
                        Success = true,
                        RedirectUrl = (await _apiHelper.GetComboSeoSectionAsync(newCart.ComboId.Value)).Url,
                    });

                return Json(new BaseResponseModel<object>()
                {
                    Success = true,
                    RedirectUrl = Url.RouteUrl("Cart")
                });
            }

            if (buyItNow)
            {
                await _genericAttributeService.SaveAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.BuyItNow, JsonConvert.SerializeObject(newCart));
                await _apiHelper.SetCurrentSrcRefAsync(LogSource.Checkout_Confirm.ToString(), "");

                return Json(new BaseResponseModel<object>
                {
                    RedirectUrl = await _apiHelper.RouteUrlAsync(routeName:"checkout", routeValues: new Dictionary<string, string> {{ "buyItNow", "true" }} ),
                    Success = true
                });
            }

            var response = await _apiHelper.RestSharpAsync<string>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Cart/Items", HttpMethod.Post, newCart);


            if (!response.Success)
                return Json(response);


            await _apiHelper.SetCurrentSrcRefAsync(LogSource.Cart_AddToCart.ToString(), "");

            _notificationService.SuccessNotification(string.Format(await _localizationService.GetResourceAsync("common.addtocartsuccess"),(await _apiHelper.RouteUrlAsync(routeName:"Cart") )));

            if (activityId.HasValue)
            {
                return Json(new BaseResponseModel<object>()
                {
                    Success = true,
                    RedirectUrl = (await _apiHelper.GetActivitySeoSectionAsync(activityId.Value)).Url,
                });

            }

            if (newCart.ComboId.HasValue)
                return Json(new BaseResponseModel<object>()
                {
                    Success = true,
                    RedirectUrl = (await _apiHelper.GetComboSeoSectionAsync(newCart.ComboId.Value)).Url,
                });
            return await RedirectToRouteAsync("Cart", false);

        }

        public async Task<IActionResult> Checkout(bool buyItNow)
        {

            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var checkoutModel = new CheckoutModel();
            checkoutModel.UsePoints = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UsePoints);
            checkoutModel.DiscountCode = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.DiscountCode);
            checkoutModel.UseTabby = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTabby);
            checkoutModel.UseTamara = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTamara);
            checkoutModel.UseApplePay = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseApplePay);
            checkoutModel.CardId = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.CardId);

            var model = await PrepareCheckOutModelAsync(checkoutModel, buyItNow);


            if (model.Success == false)
            {
                //try again with reset attrs
                await ResetCheckoutAttrsAsync();

                model = await PrepareCheckOutModelAsync(new CheckoutModel(), buyItNow);

                if (model.Success == false)
                {
                    if (buyItNow)
                        return await RedirectToRouteAsync("HomePage");
                    else
                        return await RedirectToRouteAsync("Cart");
                }
            }


            return View(model);


        }

        [HttpPost]
        public async Task<IActionResult> ConfirmOrder(bool buyItNow)
        {

            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var checkoutModel = new CheckoutModel();
            var model = new BaseResponseModel<ResponseOrderAM>();
            checkoutModel.UsePoints = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UsePoints);
            checkoutModel.DiscountCode = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.DiscountCode);
            checkoutModel.UseTamara = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTamara);
            checkoutModel.UseTabby = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTabby);
            checkoutModel.UseApplePay = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseApplePay);
            checkoutModel.CardId = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.CardId);

            var newOrder = await PrepareNewOrderItemsModelAsync(checkoutModel, buyItNow);
            if (!newOrder.Item2)
            {
                model.Success = false;
                model.Message = newOrder.Item3;
                return Json(model);
            }

            var placeOrder = await _apiHelper.RestSharpAsync<ResponseOrderAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
                "/Orders", HttpMethod.Post, newOrder.Item1);

            if (!placeOrder.Success || placeOrder.Result == null)
            {
                placeOrder.Success = false;
                placeOrder.Message = placeOrder.Message;
                return Json(placeOrder);
            }

            if (string.IsNullOrEmpty(placeOrder.Result.PaymentLink))
            {
                var msg = $"<strong>{await _localizationService.GetResourceAsync("page.payment.PaymentSuccessfulTitle")}</strong>, {await _localizationService.GetResourceAsync("page.payment.PaymentSuccess.description")}";
                _notificationService.SuccessNotification(msg);
                return await RedirectToRouteAsync("OrderDetails", false, new { orderId = placeOrder.Result.OrderId });
            }


            await _genericAttributeService.SaveAttributeAsync<int>(currentCustomer, DoJoinCustomerDefaults.LastOrderId, placeOrder.Result.OrderId);

            int waitingDelayForConfirm = 1;

            if (checkoutModel.UseApplePay)
                waitingDelayForConfirm = 2;

            if (checkoutModel.UseTabby)
                waitingDelayForConfirm = 10;

            if (checkoutModel.UseTamara)
                waitingDelayForConfirm = 3;


            await _genericAttributeService.SaveAttributeAsync<int>(currentCustomer, DoJoinCustomerDefaults.WaitingDelayForConfirm, waitingDelayForConfirm);

            placeOrder.RedirectUrl = placeOrder.Result.PaymentLink;

            //reset checkoutAttrs
            await ResetCheckoutAttrsAsync();

            return Json(placeOrder);


        }

        [HttpPost]
        public async Task<IActionResult> ApplyCheckoutAttr(CheckoutModel checkoutModel, bool buyItNow, string redirectUrl)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();

            if (checkoutModel == null)
                return await RedirectToRouteAsync("HomePage");

            await _genericAttributeService.SaveAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.DiscountCode, checkoutModel.DiscountCode);
            await _genericAttributeService.SaveAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UsePoints, checkoutModel.UsePoints);
            await _genericAttributeService.SaveAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseWallet, checkoutModel.UseWallet);


            await _genericAttributeService.SaveAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.CardId, checkoutModel.CardId);
            await _genericAttributeService.SaveAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTabby, checkoutModel.UseTabby);
            await _genericAttributeService.SaveAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseApplePay, checkoutModel.UseApplePay);
            await _genericAttributeService.SaveAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTamara, checkoutModel.UseTamara);
            await _genericAttributeService.SaveAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.CardId, checkoutModel.CardId);

            if (!string.IsNullOrWhiteSpace(redirectUrl))
                return Json(new BaseResponseModel<object>()
                {
                    RedirectUrl = redirectUrl,
                    Success = true
                });

            var withVars = await PrepareCheckOutModelAsync(checkoutModel, buyItNow);
            if (withVars.Success == false)
            {
                return Json(new BaseResponseModel<object>()
                {
                    Success = false,
                    Message = withVars.Message
                });
            }

            return Json(new BaseResponseModel<object>()
            {
                RedirectUrl = Url.RouteUrl("checkout", new { buyItNow = buyItNow }),
                Success = true
            });
        }

        #region Order checkout

        public async Task<IActionResult> OrderCheckout(int orderId)
        {

            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            if (orderId == 0)
                return await RedirectToRouteAsync("Order");

            var requestBody = new CreatePaymentAM();
            requestBody.IsTabby = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTabby);
            requestBody.IsTamara = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTamara);
            requestBody.CardId = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.CardId);

            var order = await _apiHelper.RestSharpAsync<OrderAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
                $"/Orders/{orderId}/Payments/Checkout", HttpMethod.Post, requestBody);

            if (!order.Success || order.Result == null)
            {
                await ResetCheckoutAttrsAsync();
                return await RedirectToRouteAsync("Order");
            }


            var checkoutModel = new CheckoutModel();
            checkoutModel.CheckoutAM = order.Result.BaseToBase<CheckoutAM>();
            checkoutModel.UsePoints = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UsePoints);
            checkoutModel.DiscountCode = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.DiscountCode);
            checkoutModel.UseTabby = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTabby);
            checkoutModel.UseTamara = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTamara);
            checkoutModel.UseApplePay = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseApplePay);
            checkoutModel.CardId = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.CardId);

            if (order.Result.ExpirationTime.HasValue)
                checkoutModel.ExpirationTime = order.Result.ExpirationTime;


            //CheckOut Option
            if (checkoutModel.CheckoutAM.ToBePaid > 0)
            {
                checkoutModel.ShowTabbyPaymentMethod = !(order.Result.TabbyState == TabbyState.Hide);
                checkoutModel.ShowTamaraPaymentMethod = !(order.Result.TamaraState == TabbyState.Hide);

                checkoutModel.ShowDebitPaymentMethod = true;
                checkoutModel.ShowApplePayPaymentMethod = true;
            }

            checkoutModel.ShowApplePayPaymentMethod = false;
            checkoutModel.ShowTamaraPaymentMethod = true;

            return View(checkoutModel);


        }
        [HttpPost]
        [FormValueRequired("orderId")]
        public async Task<IActionResult> ConfirmOrder(int orderId)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var requestBody = new CreatePaymentAM();
            requestBody.IsTabby = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTabby);
            requestBody.IsTamara = await _genericAttributeService.GetAttributeAsync<bool>(currentCustomer, DoJoinCustomerDefaults.UseTamara);
            requestBody.CardId = await _genericAttributeService.GetAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.CardId);

            var placeOrder = await _apiHelper.RestSharpAsync<string>(_appSettings.Get<ApiConfig>().BaseUriCore,
                $"/Orders/{orderId}/Payments", HttpMethod.Post, requestBody);

            if (!placeOrder.Success || placeOrder.Result == null)
            {
                placeOrder.Success = false;
                placeOrder.Message = placeOrder.Message;
                return Json(placeOrder);
            }

            placeOrder.RedirectUrl = placeOrder.Result;
            await _genericAttributeService.SaveAttributeAsync<int>(currentCustomer, DoJoinCustomerDefaults.LastOrderId, orderId);

            int waitingDelayForConfirm = 1;

            if (requestBody.IsTabby)
                waitingDelayForConfirm = 10;
            else if (requestBody.IsTamara)
                waitingDelayForConfirm = 3;
            else
                waitingDelayForConfirm = 2;


            await _genericAttributeService.SaveAttributeAsync<int>(currentCustomer, DoJoinCustomerDefaults.WaitingDelayForConfirm, waitingDelayForConfirm);

            //reset checkoutAttrs
            await ResetCheckoutAttrsAsync();

            return Json(placeOrder);


        }

        #endregion
        #endregion
    }
}
