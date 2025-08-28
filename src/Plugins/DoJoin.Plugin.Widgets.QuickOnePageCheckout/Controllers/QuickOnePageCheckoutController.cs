using DoJoin.Core;
using DoJoin.Core.Domain;
using DoJoin.Core.Domain.Common;
using DoJoin.Core.Domain.Customers;
using DoJoin.Core.Domain.Discounts;
using DoJoin.Core.Domain.Orders;
using DoJoin.Core.Domain.Payments;
using DoJoin.Core.Domain.Shipping;
using DoJoin.Core.Http.Extensions;
using DoJoin.Plugin.Widgets.QuickOnePageCheckout.Models;
using DoJoin.Services.Attributes;
using DoJoin.Services.Catalog;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Directory;
using DoJoin.Services.Discounts;
using DoJoin.Services.Localization;
using DoJoin.Services.Logging;
using DoJoin.Services.Orders;
using DoJoin.Services.Payments;
using DoJoin.Services.Shipping;
using DoJoin.Services.Stores;
using DoJoin.Services.Tax;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Controllers;
using DoJoin.Web.Models.Checkout;
using DoJoin.Web.Models.Common;
using DoJoin.Web.Models.Customer;
using DoJoin.Web.Models.ShoppingCart;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace DoJoin.Plugin.Widgets.QuickOnePageCheckout.Controllers
{
    [AutoValidateAntiforgeryToken]
    public partial class QuickOnePageCheckoutController : BasePluginController
    {
        #region Fields

        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly IStoreMappingService _storeMappingService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly ILocalizationService _localizationService;
        private readonly ITaxService _taxService;
        private readonly ICurrencyService _currencyService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly IOrderProcessingService _orderProcessingService;
        private readonly ICustomerService _customerService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ICountryService _countryService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly IShippingService _shippingService;
        private readonly IPaymentService _paymentService;
        private readonly IOrderTotalCalculationService _orderTotalCalculationService;
        private readonly IRewardPointService _rewardPointService;
        private readonly ILogger _logger;
        private readonly IOrderService _orderService;
        private readonly IWebHelper _webHelper;
        private readonly IAttributeParser<AddressAttribute, AddressAttributeValue> _addressAttributeParser;
        private readonly IAttributeService<AddressAttribute, AddressAttributeValue> _addressAttributeService;
        private readonly IAttributeFormatter<AddressAttribute, AddressAttributeValue> _addressAttributeFormatter;
        private readonly IDiscountService _discountService;
        private readonly IGiftCardService _giftCardService;
        private readonly ShoppingCartSettings _shoppingCartSettings;
        private readonly OrderSettings _orderSettings;
        private readonly RewardPointsSettings _rewardPointsSettings;
        private readonly PaymentSettings _paymentSettings;
        private readonly ShippingSettings _shippingSettings;
        private readonly AddressSettings _addressSettings;
        private readonly CustomerSettings _customerSettings;
        private readonly StoreInformationSettings _storeInformationSettings;
        private readonly IAddressService _addressService;
        private readonly IProductService _productService;
        private readonly IAddressModelFactory _addressModelFactory;
        private readonly ICheckoutModelFactory _checkoutModelFactory;
        private readonly IPaymentPluginManager _paymentPluginManager;
        private static readonly string[] _separator = ["___"];

        #endregion

        #region Constructors

        public QuickOnePageCheckoutController(IWorkContext workContext,
            IStoreContext storeContext,
            IStoreMappingService storeMappingService,
            IShoppingCartService shoppingCartService,
            ILocalizationService localizationService,
            ITaxService taxService,
            ICurrencyService currencyService,
            IPriceFormatter priceFormatter,
            IOrderProcessingService orderProcessingService,
            ICustomerService customerService,
            IGenericAttributeService genericAttributeService,
            ICountryService countryService,
            IStateProvinceService stateProvinceService,
            IShippingService shippingService,
            IPaymentService paymentService,
            IOrderTotalCalculationService orderTotalCalculationService,
            IRewardPointService rewardPointService,
            ILogger logger,
            IOrderService orderService,
            IWebHelper webHelper,
            IAttributeParser<AddressAttribute, AddressAttributeValue> addressAttributeParser,
            IAttributeService<AddressAttribute, AddressAttributeValue> addressAttributeService,
            IAttributeFormatter<AddressAttribute, AddressAttributeValue> addressAttributeFormatter,
            IDiscountService discountService,
            IGiftCardService giftCardService,
            ShoppingCartSettings shoppingCartSettings,
            OrderSettings orderSettings,
            RewardPointsSettings rewardPointsSettings,
            PaymentSettings paymentSettings,
            ShippingSettings shippingSettings,
            AddressSettings addressSettings,
            CustomerSettings customerSettings,
            StoreInformationSettings storeInformationSettings,
            IAddressService addressService,
            IProductService productService,
            IAddressModelFactory addressModelFactory,
            ICheckoutModelFactory checkoutModelFactory,
            IPaymentPluginManager paymentPluginManager)
        {
            _workContext = workContext;
            _storeContext = storeContext;
            _storeMappingService = storeMappingService;
            _shoppingCartService = shoppingCartService;
            _localizationService = localizationService;
            _taxService = taxService;
            _currencyService = currencyService;
            _priceFormatter = priceFormatter;
            _orderProcessingService = orderProcessingService;
            _customerService = customerService;
            _genericAttributeService = genericAttributeService;
            _countryService = countryService;
            _stateProvinceService = stateProvinceService;
            _shippingService = shippingService;
            _paymentService = paymentService;
            _orderTotalCalculationService = orderTotalCalculationService;
            _rewardPointService = rewardPointService;
            _logger = logger;
            _orderService = orderService;
            _webHelper = webHelper;
            _addressAttributeParser = addressAttributeParser;
            _addressAttributeService = addressAttributeService;
            _addressAttributeFormatter = addressAttributeFormatter;
            _discountService = discountService;
            _giftCardService = giftCardService;
            _shoppingCartSettings = shoppingCartSettings;
            _orderSettings = orderSettings;
            _rewardPointsSettings = rewardPointsSettings;
            _paymentSettings = paymentSettings;
            _shippingSettings = shippingSettings;
            _addressSettings = addressSettings;
            _customerSettings = customerSettings;
            _storeInformationSettings = storeInformationSettings;
            _addressService = addressService;
            _productService = productService;
            _addressModelFactory = addressModelFactory;
            _checkoutModelFactory = checkoutModelFactory;
            _paymentPluginManager = paymentPluginManager;
        }

        #endregion


        #region Utilities
        /// <summary>
        /// Validates address attributes
        /// </summary>
        /// <param name="attributesXml">Attributes in XML format</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the warnings
        /// </returns>
        public virtual async Task<IDictionary<int, string>> GetAttributeWarningsAsync(string attributesXml)
        {
            var warnings = new Dictionary<int, string>();

            //ensure it's our attributes
            var attributes1 = await _addressAttributeParser.ParseAttributesAsync(attributesXml);
            var attributes1Values = await _addressAttributeParser.ParseAttributeValuesAsync(attributesXml);

            //validate required address attributes (whether they're chosen/selected/entered)
            var attributes2 = await _addressAttributeService.GetAllAttributesAsync();

            foreach (var a2 in attributes2)
            {
                if (!a2.IsRequired)
                    continue;

                var found = false;
                //selected address attributes
                foreach (var a1 in attributes1)
                {
                    if (a1.Id != a2.Id)
                        continue;

                    var valuesStr = _addressAttributeParser.ParseValues(attributesXml, a1.Id);

                    found = valuesStr.Any(str1 => !string.IsNullOrEmpty(str1.Trim()));
                }

                if (!found)
                {
                    //if not found
                    var notFoundWarning = string.Format(await _localizationService.GetResourceAsync("ShoppingCart.SelectAttribute"), await _localizationService.GetLocalizedAsync(a2, a => a.Name));
                    warnings.Add(a2.Id, notFoundWarning);
                    continue;
                }
                else
                {

                        continue;
                }



            }

            return warnings;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task<bool> IsMinimumOrderPlacementIntervalValidAsync(Customer customer)
        {
            //prevent 2 orders being placed within an X seconds time frame
            if (_orderSettings.MinimumOrderPlacementInterval == 0)
                return true;

            var lastOrder = (await _orderService.SearchOrdersAsync(storeId: (await _storeContext.GetCurrentStoreAsync()).Id,
                customerId: (await _workContext.GetCurrentCustomerAsync()).Id, pageSize: 1))
                .FirstOrDefault();
            if (lastOrder == null)
                return true;

            var interval = DateTime.UtcNow - lastOrder.CreatedOnUtc;
            return interval.TotalSeconds > _orderSettings.MinimumOrderPlacementInterval;
        }

        /// <summary>
        /// Parses the value indicating whether the "pickup in store" is allowed
        /// </summary>
        /// <param name="form">The form</param>
        /// <returns>The value indicating whether the "pickup in store" is allowed</returns>
        protected virtual bool ParsePickupInStore(IFormCollection form)
        {
            var pickupInStore = false;

            var pickupInStoreParameter = form["PickupInStore"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(pickupInStoreParameter))
                bool.TryParse(pickupInStoreParameter, out pickupInStore);

            return pickupInStore;
        }

        /// <summary>
        /// Parses the pickup option
        /// </summary>
        /// <param name="cart">Shopping Cart</param>
        /// <param name="form">The form</param>
        /// <returns>
        /// The task result contains the pickup option
        /// </returns>
        protected virtual async Task<PickupPoint> ParsePickupOptionAsync(IList<ShoppingCartItem> cart, IFormCollection form)
        {
            var pickupPoint = form["pickup-points-id"].ToString().Split(_separator, StringSplitOptions.None);

            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();
            var address = customer.BillingAddressId.HasValue
                ? await _addressService.GetAddressByIdAsync(customer.BillingAddressId.Value)
                : null;

            var selectedPoint = (await _shippingService.GetPickupPointsAsync(cart, address,
                                    customer, pickupPoint[1], store.Id)).PickupPoints.FirstOrDefault(x => x.Id.Equals(pickupPoint[0]))
                                ?? throw new Exception("Pickup point is not allowed");

            return selectedPoint;
        }

        /// <summary>
        /// Saves the pickup option
        /// </summary>
        /// <param name="pickupPoint">The pickup option</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task SavePickupOptionAsync(PickupPoint pickupPoint)
        {
            var name = !string.IsNullOrEmpty(pickupPoint.Name) ?
                string.Format(await _localizationService.GetResourceAsync("Checkout.PickupPoints.Name"), pickupPoint.Name) :
                await _localizationService.GetResourceAsync("Checkout.PickupPoints.NullName");
            var pickUpInStoreShippingOption = new ShippingOption
            {
                Name = name,
                Rate = pickupPoint.PickupFee,
                Description = pickupPoint.Description,
                ShippingRateComputationMethodSystemName = pickupPoint.ProviderSystemName,
                IsPickupInStore = true
            };

            await _genericAttributeService.SaveAttributeAsync(await _workContext.GetCurrentCustomerAsync(), DoJoinCustomerDefaults.SelectedShippingOptionAttribute, pickUpInStoreShippingOption, (await _storeContext.GetCurrentStoreAsync()).Id);
            await _genericAttributeService.SaveAttributeAsync(await _workContext.GetCurrentCustomerAsync(), DoJoinCustomerDefaults.SelectedPickupPointAttribute, pickupPoint, (await _storeContext.GetCurrentStoreAsync()).Id);
        }
        #endregion

        public async Task<IActionResult> StartCheckout()
        {
            //validation

            var cart = await _shoppingCartService.GetShoppingCartAsync(await _workContext.GetCurrentCustomerAsync(), ShoppingCartType.ShoppingCart, (await _storeContext.GetCurrentStoreAsync()).Id);

            if (!cart.Any())
                return RedirectToRoute("ShoppingCart");

            var cartProductIds = cart.Select(ci => ci.ProductId).ToArray();
            var downloadableProductsRequireRegistration = _customerSettings.RequireRegistrationForDownloadableProducts && await _productService.HasAnyDownloadableProductAsync(cartProductIds);



            if (await _customerService.IsGuestAsync(await _workContext.GetCurrentCustomerAsync()) && (!_orderSettings.AnonymousCheckoutAllowed || downloadableProductsRequireRegistration))
                return Json(new { success = 0, message = "Anonymous checkout is not allowed" });

            var AddressModel = new CustomerAddressEditModel();
            await _addressModelFactory.PrepareAddressModelAsync(AddressModel.Address,
                    address: null,
                    excludeProperties: false,
                    addressSettings: _addressSettings,
                    loadCountries: async () => await _countryService.GetAllCountriesForBillingAsync((await _workContext.GetWorkingLanguageAsync()).Id),
                    prePopulateWithCustomerFields: true,
                    customer: await _workContext.GetCurrentCustomerAsync(),
                    overrideAttributesXml: "");



            var model = new QuickOnePageCheckoutModel
            {
                ShippingRequired = !( _shippingSettings.ShipToSameAddress  && await _shoppingCartService.ShoppingCartRequiresShippingAsync(cart)),
                DisableBillingAddressCheckoutStep = _orderSettings.DisableBillingAddressCheckoutStep,
                AddressModel = AddressModel
            };

            var customer = await _workContext.GetCurrentCustomerAsync();

            //discount and gift card boxes
            model.DiscountBox.Display = _shoppingCartSettings.ShowDiscountBox;
            var discountCouponCodes = await _customerService.ParseAppliedDiscountCouponCodesAsync(await _workContext.GetCurrentCustomerAsync());
            foreach (var couponCode in discountCouponCodes)
            {
                var discount = await (await _discountService.GetAllDiscountsAsync(couponCode: couponCode))
                    .FirstOrDefaultAwaitAsync(async d => d.RequiresCouponCode && (await _discountService.ValidateDiscountAsync(d, customer, discountCouponCodes)).IsValid);

                if (discount != null)
                {
                    model.DiscountBox.AppliedDiscountsWithCodes.Add(new DiscountBoxModel.DiscountInfoModel
                    {
                        Id = discount.Id,
                        CouponCode = discount.CouponCode
                    });
                }
            }

            model.GiftCardBox.Display = _shoppingCartSettings.ShowGiftCardBox;

            (decimal? shoppingCartTotalBase,
                decimal orderDiscountAmount,
                List<Discount> orderTotalAppliedDiscounts,
                List<AppliedGiftCard> appliedGiftCards,
                int redeemedRewardPoints,
                decimal redeemedRewardPointsAmount)=
                await _orderTotalCalculationService.GetShoppingCartTotalAsync(
                 cart);

            if (_shippingSettings.AllowPickupInStore)
            {
                //set value indicating that "pick up in store" option has not been chosen
                await _genericAttributeService.SaveAttributeAsync<PickupPoint>(await _workContext.GetCurrentCustomerAsync(), DoJoinCustomerDefaults.SelectedPickupPointAttribute, null, (await _storeContext.GetCurrentStoreAsync()).Id);
            }

            //gift cards
            if (appliedGiftCards != null && appliedGiftCards.Any())
            {
                foreach (var appliedGiftCard in appliedGiftCards)
                {
                    var gcModel = new QopcGiftCard
                    {
                        Id = appliedGiftCard.GiftCard.Id,
                        CouponCode = appliedGiftCard.GiftCard.GiftCardCouponCode,
                    };
                    decimal amountCanBeUsed = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(appliedGiftCard.AmountCanBeUsed, await _workContext.GetWorkingCurrencyAsync());
                    gcModel.Amount = await _priceFormatter.FormatPriceAsync(-amountCanBeUsed, true, false);

                    decimal remainingAmountBase = await _giftCardService.GetGiftCardRemainingAmountAsync(appliedGiftCard.GiftCard) - appliedGiftCard.AmountCanBeUsed;
                    decimal remainingAmount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(remainingAmountBase, await _workContext.GetWorkingCurrencyAsync());
                    gcModel.Remaining = await _priceFormatter.FormatPriceAsync(remainingAmount, true, false);

                    model.GiftCardBox.GiftCards.Add(gcModel);
                }
            }

            if (customer.ShippingAddressId == null) {
               var address =  await _customerService.GetAddressesByCustomerIdAsync(customer.Id);
                if (address.Any())
                {
                    customer.ShippingAddressId = address.FirstOrDefault().Id;
                   await _customerService.UpdateCustomerAsync(customer);
                }
            }

                return View(model);
        }

        public async Task<IActionResult> QopcBillingAddressList()
        {
            try
            {
                //validation
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();

                var cart = await _shoppingCartService.GetShoppingCartAsync(
                    currentCustomer,
                    ShoppingCartType.ShoppingCart, (await _storeContext.GetCurrentStoreAsync()).Id);

                if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });


                if (await _customerService.IsGuestAsync(await _workContext.GetCurrentCustomerAsync()) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });

                //model is not valid. redisplay the form with errors
                var model = await _checkoutModelFactory.PrepareBillingAddressModelAsync(cart,
                    prePopulateNewAddressWithCustomerFields: true);

                //check whether "billing address" step is enabled
                if (_orderSettings.DisableBillingAddressCheckoutStep)
                {
                    return Json(new { success = 0, message = "DisabledBillingAddressCheckoutStep" });
                }

                if (model.ExistingAddresses.Any())
                {
                    
                    if (await _customerService.GetCustomerBillingAddressAsync(currentCustomer) == null)
                    {
                        var address = (await _customerService.GetAddressesByCustomerIdAsync(currentCustomer.Id)).FirstOrDefault(a => a.Id == model.ExistingAddresses.FirstOrDefault().Id);
                        if (address == null)
                            return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });

                        currentCustomer.BillingAddressId = address.Id;
                      await  _customerService.UpdateCustomerAsync(currentCustomer);
                    }

                    var finalModel = model.ExistingAddresses.Select(x =>
                    new QopcAddressModel
                    {
                        Address = x,
                        Selected = (x.Id == currentCustomer.BillingAddressId)
                    });
                    finalModel = finalModel.OrderByDescending(i => i.Selected).ToList();

                    var result = Json(new { success = 1, item = finalModel });

                    return result;
                }
                else
                {
                    return Json(new { success = 1, data = "null" });
                }
            }

            catch (Exception exc)
            {
                var msg = "Error retrieving billing addresses";
                await _logger.ErrorAsync(msg, exc,await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }

        }

        public async Task<IActionResult> QopcSelectBillingAddress(int addressId)
        {
            try
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();

                if (await _customerService.IsGuestAsync(currentCustomer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });


                 var address = (await _customerService.GetAddressesByCustomerIdAsync(currentCustomer.Id)).FirstOrDefault(a => a.Id == addressId);

                if (address == null)
                    return Json(new { success = 0, message = "Address Invalid" });


                currentCustomer.BillingAddressId = address.Id;
               await  _customerService.UpdateCustomerAsync(currentCustomer);

                return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });

            }
            catch (Exception exc)
            {
                var msg = "Error selecting billing address";
                await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> QopcCreateUpdateBillingAddress(AddressModel model,IFormCollection form)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (!await _customerService.IsRegisteredAsync(customer))
                    ModelState.AddModelError("OtherMessage", "Access Denied!");

                //custom address attributes
                var customAttributes = await _addressAttributeParser.ParseCustomAttributesAsync(form, DoJoinCommonDefaults.AddressAttributeControlName);

                var customAttributeWarnings = await GetAttributeWarningsAsync(customAttributes);
                foreach (var error in customAttributeWarnings)
                {
                    ModelState.AddModelError($"address_attribute_{error.Key}", error.Value);
                }
                var alladdress = (await _customerService.GetAddressesByCustomerIdAsync(customer.Id));

                if (ModelState.IsValid)
                {

                    //Update address
                    if (model.Id > 0)
                    {
                        //find address (ensure that it belongs to the current customer)
                        var address = alladdress.FirstOrDefault(a => a.Id == model.Id);
                        if (address == null)
                        //address is not found\
                        {
                            var errors = ModelState.Select(i => new JsonModelError()
                            {

                                Name = "OtherMessage",
                                Error = "Billing address not found"
                            });
                            return Json(new { success = 0, message = errors });
                        }
                        customer.BillingAddressId = address.Id;
                        await _customerService.UpdateCustomerAsync(customer);

                        address = model.ToEntity(address);
                        address.CustomAttributes = customAttributes;
                       await _addressService.UpdateAddressAsync(address);

                        return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });

                    }

                    //Create address
                    else
                    {
                        var address = model.ToEntity();
                        address.CustomAttributes = customAttributes;
                        address.CreatedOnUtc = DateTime.UtcNow;

                        //some validation
                        if (address.CountryId == 0)
                            address.CountryId = null;

                        if (address.StateProvinceId == 0)
                            address.StateProvinceId = null;

                        await _addressService.InsertAddressAsync(address);
                        await _customerService.InsertCustomerAddressAsync(customer,address);

                       await  _customerService.UpdateCustomerAsync(customer);


                        customer.BillingAddressId = address.Id;

                       await _customerService.UpdateCustomerAsync(customer);

                        return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });

                    }
                }
                else
                {
                    ///var errors = new List<JsonModelError>();
                    var errors = ModelState.Select(i => new JsonModelError()
                    {
                        Name = i.Key,
                        Error = i.Value.Errors.Any() ? i.Value.Errors.FirstOrDefault().ErrorMessage : ""
                    });
                    return Json(new { success = 0, message = errors });

                }

            }
            catch (Exception exc)
            {
                var msg = "Error creating or updating billing address";
               await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }
        }


        public async Task<IActionResult> QopcShippingAddressList()
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                //validation
                var cart = await _shoppingCartService.GetShoppingCartAsync(
                                    customer,
                                    ShoppingCartType.ShoppingCart,
                                    (await _storeContext.GetCurrentStoreAsync()).Id);

                if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });


                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { redirect = Url.RouteUrl("HomePage") });


                //model
                var model = await _checkoutModelFactory.PrepareShippingAddressModelAsync(cart,prePopulateNewAddressWithCustomerFields: true);


                if (model.ExistingAddresses.Any())
                {

                    if (_addressService.GetAddressByIdAsync(customer.Id) == null)
                    {
                        var alladdress = (await _customerService.GetAddressesByCustomerIdAsync(customer.Id));

                        var address = alladdress.FirstOrDefault(a => a.Id == model.ExistingAddresses.FirstOrDefault().Id);
                        if (address == null)
                            return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });

                        customer.ShippingAddressId = address.Id;
                        await _customerService.UpdateCustomerAsync(customer);
                    }

                    var finalModel = model.ExistingAddresses.Select(x =>
                    new QopcAddressModel
                    {
                        Address = x,
                        Selected = (x.Id == customer.ShippingAddressId)
                    });
                    finalModel = finalModel.OrderByDescending(i => i.Selected).ToList();

                    var result = Json(new { success = 1, item = finalModel });

                    return result;

                }
                else
                {
                    return Json(new { success = 1, data = "null" });

                }

            }
            catch (Exception exc)
            {
                var msg = "Error receiving shipping addresses";
                await _logger.ErrorAsync(msg, exc,await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }

        }

        public async Task<IActionResult> QopcSelectShippingAddress(int addressId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();


                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });

                var alladdress = (await _customerService.GetAddressesByCustomerIdAsync(customer.Id));

                var address = alladdress.FirstOrDefault(a => a.Id == addressId);
                if (address == null)
                    return Json(new { success = 0, message = "Address Invalid" });


                customer.ShippingAddressId = address.Id;
               await _customerService.UpdateCustomerAsync(customer);

                return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });


            }
            catch (Exception exc)
            {
                var msg = "خطا در انتخاب آدرس ارسال";
                await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }
        }

        [HttpPost]
        public async Task<IActionResult> QopcCreateUpdateShippingAddress(AddressModel model, IFormCollection form)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (!await _customerService.IsRegisteredAsync(customer))
                    ModelState.AddModelError("OtherMessage", "خطا در دسترسی!");

                //custom address attributes
                var customAttributes = await _addressAttributeParser.ParseCustomAttributesAsync(form, DoJoinCommonDefaults.AddressAttributeControlName);

                var customAttributeWarnings = await  GetAttributeWarningsAsync(customAttributes);
                foreach (var error in customAttributeWarnings)
                {
                    ModelState.AddModelError($"address_attribute_{error.Key}", error.Value);
                }


                if (ModelState.IsValid)
                {
                    //Update address
                    if (model.Id > 0)
                    {

                        //find address (ensure that it belongs to the current customer)
                        var alladdress = (await _customerService.GetAddressesByCustomerIdAsync(customer.Id));
                        var address = alladdress.FirstOrDefault(a => a.Id == model.Id);
                        if (address == null)
                        //address is not found\
                        {
                            var errors = ModelState.Select(i => new JsonModelError()
                            {

                                Name = "OtherMessage",
                                Error = "Shipping address not found"
                            });
                            return Json(new { error = 1, message = errors });
                        }
                        customer.ShippingAddressId = address.Id;
                        await _customerService.UpdateCustomerAsync(customer);

                        address = model.ToEntity(address);
                        address.CustomAttributes = customAttributes;
                        await _addressService.UpdateAddressAsync(address);

                        return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });

                    }

                    //Create address
                    else
                    {
                        var address = model.ToEntity();
                        address.CustomAttributes = customAttributes;
                        address.CreatedOnUtc = DateTime.UtcNow;
                        //some validation
                        if (address.CountryId == 0)
                            address.CountryId = null;
                        if (address.StateProvinceId == 0)
                            address.StateProvinceId = null;

                       await _customerService.InsertCustomerAddressAsync(customer, address);
                       await _customerService.UpdateCustomerAsync(customer);

                        customer .ShippingAddressId= address.Id;

                        await _customerService.UpdateCustomerAsync(await _workContext.GetCurrentCustomerAsync());
                        return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });

                    }

                }
                else
                {
                    ///var errors = new List<JsonModelError>();
                    var errors = ModelState.Select(i => new JsonModelError()
                    {
                        Name = i.Key,
                        Error = i.Value.Errors.Any() ? i.Value.Errors.FirstOrDefault().ErrorMessage : ""
                    });
                    return Json(new { success = 0, message = errors });

                }

            }
            catch (Exception exc)
            {
                var msg = "Error on update shipping address";
               await _logger.ErrorAsync(msg, exc,await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }
        }

        public async Task<IActionResult> QopcDeleteAddress(int addressId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    var errors = ModelState.Select(i => new JsonModelError()
                    {

                        Name = "OtherMessage",
                        Error = "Access Denied!"
                    });
                    return Json(new { error = 1, message = errors });
                }

                var alladdress = (await _customerService.GetAddressesByCustomerIdAsync(customer.Id));

                //find address (ensure that it belongs to the current customer)
                var address = alladdress.FirstOrDefault(a => a.Id == addressId);
                if (address != null)
                {
                    customer.BillingAddressId = null;
                    customer.ShippingAddressId = null;

                    await _customerService.RemoveCustomerAddressAsync(customer, address);
                    await _customerService.UpdateCustomerAsync(customer);
                    //now delete the address record
                    await _addressService.DeleteAddressAsync(address);

                    return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });
                }
                else
                {
                    var errors = ModelState.Select(i => new JsonModelError()
                    {

                        Name = "OtherMessage",
                        Error = "Address not found"
                    });
                    return Json(new { success = 0, message = errors });
                }

            }
            catch (Exception exc)
            {
                var msg = "Error deleting address";
                await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }
        }

        public async Task<IActionResult> QopcShippingMethodList()
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                //validation
                var cart = await _shoppingCartService.GetShoppingCartAsync(
                                    customer,
                                    ShoppingCartType.ShoppingCart,
                                    (await _storeContext.GetCurrentStoreAsync()).Id);


                if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });


                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });


                if (!await _shoppingCartService.ShoppingCartRequiresShippingAsync(cart))
                {
                    await _genericAttributeService.SaveAttributeAsync<ShippingOption>(customer, DoJoinCustomerDefaults.SelectedShippingOptionAttribute, null, (await _storeContext.GetCurrentStoreAsync()).Id);
                    return Json(new { success = 1, data = "null" });
                }

                //model
                var model = await _checkoutModelFactory.PrepareShippingMethodModelAsync(cart,await _customerService.GetCustomerShippingAddressAsync(customer));

                var SelectedShippingOption = await _genericAttributeService.GetAttributeAsync<ShippingOption>(
                        await _workContext.GetCurrentCustomerAsync(),DoJoinCustomerDefaults.SelectedShippingOptionAttribute, (await _storeContext.GetCurrentStoreAsync()).Id);


                if (SelectedShippingOption==null)
                {
                    //if we have only one shipping method, then a customer doesn't have to choose a shipping method
                    await _genericAttributeService.SaveAttributeAsync(await _workContext.GetCurrentCustomerAsync(),
                        DoJoinCustomerDefaults.SelectedShippingOptionAttribute,
                        model.ShippingMethods.First().ShippingOption,
                        _storeContext.GetCurrentStore().Id);

                    return Json(new { success = 1, item = model });
                }

                if (_shippingSettings.BypassShippingMethodSelectionIfOnlyOne &&
                model.ShippingMethods.Count == 1)
                {
                    //if we have only one shipping method, then a customer doesn't have to choose a shipping method
                   await _genericAttributeService.SaveAttributeAsync(await _workContext.GetCurrentCustomerAsync(),
                        DoJoinCustomerDefaults.SelectedShippingOptionAttribute,
                        model.ShippingMethods.First().ShippingOption,
                        _storeContext.GetCurrentStore().Id);

                    return Json(new { success = 1, data = "null" });

                }

                return Json(new { success = 1, item = model });

            }
            catch (Exception exc)
            {
                var msg = "Error receiving shipping methods";
               await  _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }

        }


        public async Task<IActionResult> QopcSelectShippingMethod(string shippingoption, IFormCollection form)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                //validation
                var cart = await _shoppingCartService.GetShoppingCartAsync(
                                    customer,
                                    ShoppingCartType.ShoppingCart,
                                    (await _storeContext.GetCurrentStoreAsync()).Id);

                if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });


                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });


                if (!await _shoppingCartService.ShoppingCartRequiresShippingAsync(cart))
                {
                   await _genericAttributeService.SaveAttributeAsync<ShippingOption>(
                       await _workContext.GetCurrentCustomerAsync(),
                        DoJoinCustomerDefaults.SelectedShippingOptionAttribute,
                        null, _storeContext.GetCurrentStore().Id);

                    return Json(new { success = 0, message = "Shipping Not Required" });


                }

                //pickup point
                if (_shippingSettings.AllowPickupInStore && _orderSettings.DisplayPickupInStoreOnShippingMethodPage)
                {
                    var pickupInStore = ParsePickupInStore(form);
                    if (pickupInStore)
                    {
                        var pickupOption = await ParsePickupOptionAsync(cart,form);
                        await SavePickupOptionAsync(pickupOption);

                        return Json(new { success = 0, message = "Shipping Not Required" });
                    }

                    //set value indicating that "pick up in store" option has not been chosen
                    await _genericAttributeService.SaveAttributeAsync<PickupPoint>(await _workContext.GetCurrentCustomerAsync(), DoJoinCustomerDefaults.SelectedPickupPointAttribute, null, (await _storeContext.GetCurrentStoreAsync()).Id);
                }

                //parse selected method 
                if (string.IsNullOrEmpty(shippingoption))
                    throw new Exception("Selected shipping method can't be parsed");
                var splittedOption = shippingoption.Split(new[] { "___" }, StringSplitOptions.RemoveEmptyEntries);
                if (splittedOption.Length != 2)
                    throw new Exception("Selected shipping method can't be parsed");
                var selectedName = splittedOption[0];
                var shippingRateComputationMethodSystemName = splittedOption[1];

                //find it
                //performance optimization. try cache first
                var shippingOptions = await _genericAttributeService.GetAttributeAsync<List<ShippingOption>>(await _workContext.GetCurrentCustomerAsync(),
                    DoJoinCustomerDefaults.OfferedShippingOptionsAttribute, (await _storeContext.GetCurrentStoreAsync()).Id);
                if (shippingOptions == null || !shippingOptions.Any())
                {
                    //not found? let's load them using shipping service
                    shippingOptions = (await _shippingService.GetShippingOptionsAsync(cart, await _customerService.GetCustomerShippingAddressAsync(await _workContext.GetCurrentCustomerAsync()),
                        await _workContext.GetCurrentCustomerAsync(), shippingRateComputationMethodSystemName, (await _storeContext.GetCurrentStoreAsync()).Id)).ShippingOptions.ToList();
                }
                else
                {
                    //loaded cached results. let's filter result by a chosen shipping rate computation method
                    shippingOptions = shippingOptions.Where(so => so.ShippingRateComputationMethodSystemName.Equals(shippingRateComputationMethodSystemName, StringComparison.InvariantCultureIgnoreCase))
                        .ToList();
                }

                var shippingOption = shippingOptions
                    .Find(so => !string.IsNullOrEmpty(so.Name) && so.Name.Equals(selectedName, StringComparison.InvariantCultureIgnoreCase));
                if (shippingOption == null)
                    throw new Exception("Selected shipping method can't be loaded");

                //save
                await _genericAttributeService.SaveAttributeAsync(await _workContext.GetCurrentCustomerAsync(), DoJoinCustomerDefaults.SelectedShippingOptionAttribute, shippingOption, (await _storeContext.GetCurrentStoreAsync()).Id);

                return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });


            }
            catch (Exception exc)
            {
                var msg = "Error selecting shipping method";
                await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }
        }


        public async Task<IActionResult> QopcPaymentMethodList()
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                //validation
                var cart = await _shoppingCartService.GetShoppingCartAsync(
                                    customer,
                                    ShoppingCartType.ShoppingCart,
                                    (await _storeContext.GetCurrentStoreAsync()).Id);

                if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });


                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });

                //Check whether payment workflow is required
                //we ignore reward points during cart total calculation
                var isPaymentWorkflowRequired = await _orderProcessingService.IsPaymentWorkflowRequiredAsync(cart);
                if (!isPaymentWorkflowRequired)
                {
                   await _genericAttributeService.SaveAttributeAsync<string>(
                       await _workContext.GetCurrentCustomerAsync(),
                        DoJoinCustomerDefaults.SelectedPaymentMethodAttribute, null, _storeContext.GetCurrentStore().Id);
                    return Json(new { success = 0, message = "" });
                }

                //filter by country
                int filterByStateId = 0;
                var customerBillingAddress = await _customerService.GetCustomerBillingAddressAsync(customer);
                if (_addressSettings.CountryEnabled &&
                    customerBillingAddress != null &&
                    customerBillingAddress.StateProvinceId != null)
                {
                    filterByStateId = customerBillingAddress.StateProvinceId.Value;
                }

                //model
                var paymentMethodModel = await _checkoutModelFactory.PreparePaymentMethodModelAsync(cart, filterByStateId);

                var SelectedPaymentMethod = await _genericAttributeService.GetAttributeAsync<string>(await _workContext.GetCurrentCustomerAsync(),
           DoJoinCustomerDefaults.SelectedPaymentMethodAttribute, (await _storeContext.GetCurrentStoreAsync()).Id);

                if (string.IsNullOrEmpty(SelectedPaymentMethod))
                {
                    if (paymentMethodModel.PaymentMethods.Any())
                    {

                        await _genericAttributeService.SaveAttributeAsync(await _workContext.GetCurrentCustomerAsync(),
                            DoJoinCustomerDefaults.SelectedPaymentMethodAttribute,
                            paymentMethodModel.PaymentMethods.FirstOrDefault().PaymentMethodSystemName,
                            _storeContext.GetCurrentStore().Id);
                    }
                }

                //reward points
                if (_rewardPointsSettings.Enabled)
                {
                    paymentMethodModel.UseRewardPoints = await _genericAttributeService.GetAttributeAsync<bool>(await _workContext.GetCurrentCustomerAsync(), DoJoinCustomerDefaults.UseRewardPointsDuringCheckoutAttribute, (await _storeContext.GetCurrentStoreAsync()).Id);
                }

                if (_paymentSettings.BypassPaymentMethodSelectionIfOnlyOne &&
                    paymentMethodModel.PaymentMethods.Count == 1 && !paymentMethodModel.DisplayRewardPoints)
                {
                    //if we have only one payment method and reward points are disabled or the current customer doesn't have any reward points
                    //so customer doesn't have to choose a payment method

                   await _genericAttributeService.SaveAttributeAsync(await _workContext.GetCurrentCustomerAsync(),
                        DoJoinCustomerDefaults.SelectedShippingOptionAttribute,
                        paymentMethodModel.PaymentMethods[0].PaymentMethodSystemName,
                        (await _storeContext.GetCurrentStoreAsync()).Id);
                    return Json(new { success = 1, item = paymentMethodModel });

                }

     

                return Json(new { success = 1, item = paymentMethodModel });

            }
            catch (Exception exc)
            {
                var msg = "Error receiving payment methods";
                await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }

        }

        public async Task<IActionResult> QopcSelectPaymentMethod(string paymentmethod, bool UseRewardPoints)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                    //validation
                    var cart = await _shoppingCartService.GetShoppingCartAsync(
                                        customer,
                                        ShoppingCartType.ShoppingCart,
                                        (await _storeContext.GetCurrentStoreAsync()).Id);

                    if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });


                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });


                // reward points
                if (_rewardPointsSettings.Enabled)
                {
                   await _genericAttributeService.SaveAttributeAsync(await _workContext.GetCurrentCustomerAsync(),
                        DoJoinCustomerDefaults.UseRewardPointsDuringCheckoutAttribute, UseRewardPoints,
                        (await _storeContext.GetCurrentStoreAsync()).Id);
                }

                //Check whether payment workflow is required
                var isPaymentWorkflowRequired = await _orderProcessingService.IsPaymentWorkflowRequiredAsync(cart);
                if (!isPaymentWorkflowRequired)
                {
                    await _genericAttributeService.SaveAttributeAsync<string>(await _workContext.GetCurrentCustomerAsync(),
                        DoJoinCustomerDefaults.SelectedPaymentMethodAttribute, null, (await _storeContext.GetCurrentStoreAsync()).Id);
                    return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });
                }

                //payment method 
                if (String.IsNullOrEmpty(paymentmethod))
                    return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });

                var paymentMethodInst = await _paymentPluginManager
                      .LoadPluginBySystemNameAsync(paymentmethod, await _workContext.GetCurrentCustomerAsync(), (await _storeContext.GetCurrentStoreAsync()).Id);
                
                if (paymentMethodInst == null ||
                    !_paymentPluginManager.IsPluginActive(paymentMethodInst) )
                    return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });

                //save
                await _genericAttributeService.SaveAttributeAsync(await _workContext.GetCurrentCustomerAsync(),
                    DoJoinCustomerDefaults.SelectedPaymentMethodAttribute, paymentmethod, (await _storeContext.GetCurrentStoreAsync()).Id);
                
                await HttpContext.Session.SetAsync<ProcessPaymentRequest>("OrderPaymentInfo", null);


                return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });


            }
            catch (Exception exc)
            {
                var msg = "Error in selecting payment type";
                await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }
        }

        public async Task<IActionResult> QOpcPreparePaymentInfo()
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                //validation
                var cart = await _shoppingCartService.GetShoppingCartAsync(
                                    customer,
                                    ShoppingCartType.ShoppingCart,
                                    (await _storeContext.GetCurrentStoreAsync()).Id);

                if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });

                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });


                var paymentMethodSystemName = await _genericAttributeService.GetAttributeAsync<string>(
                await  _workContext.GetCurrentCustomerAsync(),
               DoJoinCustomerDefaults.SelectedPaymentMethodAttribute,
                (await _storeContext.GetCurrentStoreAsync()).Id);


                var paymentMethod = await _paymentPluginManager
                    .LoadPluginBySystemNameAsync(paymentMethodSystemName, await _workContext.GetCurrentCustomerAsync(), (await _storeContext.GetCurrentStoreAsync()).Id);
                if (paymentMethod == null)
                    return Json(new { success = 0, message = "Please choose a payment method." });

                //If we got this far, something failed, redisplay form
                //return payment info page
                var paymenInfoModel = await _checkoutModelFactory.PreparePaymentInfoModelAsync(paymentMethod);


                var P_info = await RenderPartialViewToStringAsync("QOpcPaymentInfo", paymenInfoModel);

                //P_info.Replace("alert alert-success", "alert alert-success d-none");

                if (!P_info.Contains("btnSavePayment"))
                {
                    var paymentInfo = new ProcessPaymentRequest();
                    //session save
                    await HttpContext.Session.SetAsync("OrderPaymentInfo", paymentInfo);
                }

                return Json(new { success = 1, message = P_info });

            }
            catch (Exception exc)
            {
                var msg = "Error when receiving payment info";
                await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }
        }

        [HttpPost]
        public async Task<IActionResult> QOpcSavePaymentInfo(IFormCollection form)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                //validation
                var cart = await _shoppingCartService.GetShoppingCartAsync(
                                    customer,
                                    ShoppingCartType.ShoppingCart,
                                    (await _storeContext.GetCurrentStoreAsync()).Id);


                if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });

                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });


                var paymentMethodSystemName = await _genericAttributeService.GetAttributeAsync<string>(customer,
               DoJoinCustomerDefaults.SelectedPaymentMethodAttribute
               ,(await _storeContext.GetCurrentStoreAsync()).Id);

                var paymentMethod = await _paymentPluginManager
                    .LoadPluginBySystemNameAsync(paymentMethodSystemName, customer, (await _storeContext.GetCurrentStoreAsync()).Id);
                if (paymentMethod == null)
                    return Json(new { success = 0, message = "Please Select your payment method" });


                var warnings = await paymentMethod.ValidatePaymentFormAsync(form);
                foreach (var warning in warnings)
                    ModelState.AddModelError("", warning);


                var paymenInfoModel = await _checkoutModelFactory.PreparePaymentInfoModelAsync(paymentMethod);

                if (ModelState.IsValid)
                {
                    //get payment info
                    var paymentInfo = await paymentMethod.GetPaymentInfoAsync(form);

                    //session save
                   await HttpContext.Session.SetAsync("OrderPaymentInfo", paymentInfo);

                    var confirmOrderModel = await _checkoutModelFactory.PrepareConfirmOrderModelAsync(cart);

                    return Json(new { success = 1, message = await RenderPartialViewToStringAsync("QOpcPaymentInfo", paymenInfoModel) });
                }
                //If we got this far, something failed, redisplay form

                return Json(new { success = 0, message = await RenderPartialViewToStringAsync("QOpcPaymentInfo", paymenInfoModel) });

            }
            catch (Exception exc)
            {
                var msg = "خطا در ذخیره اطلاعات پرداخت";
               await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }
        }

        [HttpPost]
        public async Task<IActionResult> QopcApplyDiscountCoupon(string discountcouponcode, IFormCollection form)
        {

            try
            {

                var customer = await _workContext.GetCurrentCustomerAsync();

                //validation
                var cart = await _shoppingCartService.GetShoppingCartAsync(
                                    customer,
                                    ShoppingCartType.ShoppingCart,
                                    (await _storeContext.GetCurrentStoreAsync()).Id);

                if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });


                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });



                //trim
                if (discountcouponcode != null)
                    discountcouponcode = discountcouponcode.Trim();


                var model = new DiscountBoxModel();
                if (!String.IsNullOrWhiteSpace(discountcouponcode))
                {
                    //we find even hidden records here. this way we can display a user-friendly message if it's expired
                    var discounts = (await _discountService.GetAllDiscountsAsync(couponCode: discountcouponcode, showHidden: true))
                        .Where(d => d.RequiresCouponCode)
                        .ToList();
                    if (discounts.Any())
                    {
                        var userErrors = new List<string>();
                        var anyValidDiscount = await discounts.AnyAwaitAsync(async discount =>
                        {
                            var validationResult = await _discountService.ValidateDiscountAsync(discount, await _workContext.GetCurrentCustomerAsync(), new[] { discountcouponcode });
                            userErrors.AddRange(validationResult.Errors);

                            return validationResult.IsValid;
                        });

                        if (anyValidDiscount)
                        {
                            //valid
                            await _customerService.ApplyDiscountCouponCodeAsync(await _workContext.GetCurrentCustomerAsync(), discountcouponcode);
                            model.Messages.Add(await _localizationService.GetResourceAsync("ShoppingCart.DiscountCouponCode.Applied"));
                            model.IsApplied = true;
                        }
                        else
                        {
                            if (userErrors.Any())
                                //some user errors
                                model.Messages = userErrors;
                            else
                                //general error text
                                model.Messages.Add(await _localizationService.GetResourceAsync("ShoppingCart.DiscountCouponCode.WrongDiscount"));
                                 model.IsApplied = false;
                        }
                    }
                    else
                    {
                        //discount cannot be found
                        model.Messages.Add(await _localizationService.GetResourceAsync("ShoppingCart.DiscountCouponCode.CannotBeFound"));
                        model.IsApplied = false;
                    }

                }
                else
                {

                    model.Messages.Add(await _localizationService.GetResourceAsync("ShoppingCart.DiscountCouponCode.EmptyDiscount"));
                    model.IsApplied = false;
                }

                return Json(new { success = 1, message = model });


            }
            catch (Exception exc)
            {
                var msg = "Erro on reguster discount code";
                await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }

        }


        [HttpPost]
        public async Task<IActionResult> QopcRemoveDiscountCoupon()
        {

            try
            {
                    var customer = await _workContext.GetCurrentCustomerAsync();

                    //validation
                    var cart = await _shoppingCartService.GetShoppingCartAsync(
                                        customer,
                                        ShoppingCartType.ShoppingCart,
                                        (await _storeContext.GetCurrentStoreAsync()).Id);

                    if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });


                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });


                    //clear them
                    await _genericAttributeService.SaveAttributeAsync<string>(customer, DoJoinCustomerDefaults.DiscountCouponCodeAttribute, null);


                    return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });

            }
            catch (Exception exc)
            {
                var msg = exc.Message;
                await _logger.ErrorAsync(msg, exc,await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }



        }

        [HttpPost]
        public async Task<IActionResult> QopcApplyGiftCard(string giftcardcouponcode)
        {

            try
            {

                var customer = await _workContext.GetCurrentCustomerAsync();

                //validation
                var cart = await _shoppingCartService.GetShoppingCartAsync(
                                    customer,
                                    ShoppingCartType.ShoppingCart,
                                    (await _storeContext.GetCurrentStoreAsync()).Id);

                if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });

                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });

                //trim
                if (giftcardcouponcode != null)
                    giftcardcouponcode = giftcardcouponcode.Trim();



                var model = new GiftCardBoxModel();
                if (!await _shoppingCartService.ShoppingCartIsRecurringAsync(cart))
                {
                    if (!String.IsNullOrWhiteSpace(giftcardcouponcode))
                    {
                        var giftCard = (await _giftCardService.GetAllGiftCardsAsync(giftCardCouponCode: giftcardcouponcode)).FirstOrDefault();
                        bool isGiftCardValid = giftCard != null && await _giftCardService.IsGiftCardValidAsync(giftCard);
                        if (isGiftCardValid)
                        {
                            await _customerService.ApplyGiftCardCouponCodeAsync(customer,giftcardcouponcode);
                            await _customerService.UpdateCustomerAsync(customer);
                            model.Message = await _localizationService.GetResourceAsync("ShoppingCart.GiftCardCouponCode.Applied");
                            model.IsApplied = true;
                        }
                        else
                        {
                            model.Message = await _localizationService.GetResourceAsync("ShoppingCart.GiftCardCouponCode.WrongGiftCard");
                            model.IsApplied = false;
                        }
                    }
                    else
                    {

                        model.Message = await _localizationService.GetResourceAsync("ShoppingCart.GiftCardCouponCode.EmptyGiftCard");
                        model.IsApplied = false;
                    }
                }
                else
                {
                    model.Message = await _localizationService.GetResourceAsync("ShoppingCart.GiftCardCouponCode.DontWorkWithAutoshipProducts");
                    model.IsApplied = false;
                }


                return Json(new { success = 1, message = model });


            }
            catch (Exception exc)
            {
                var msg = "Error on submiting git card";
                await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }

        }


        [HttpPost]
        public async Task<IActionResult> QopcRemoveGiftCard(int giftcardcouponcode)
        {

            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                //validation
                var cart = await _shoppingCartService.GetShoppingCartAsync(
                                    customer,
                                    ShoppingCartType.ShoppingCart,
                                    (await _storeContext.GetCurrentStoreAsync()).Id);

                if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });



                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });


                var model = new ShoppingCartModel();

                //get gift card identifier
                var gc = await _giftCardService.GetGiftCardByIdAsync(giftcardcouponcode);
                if (gc != null)
                {
                    await _customerService.RemoveGiftCardCouponCodeAsync(customer,gc.GiftCardCouponCode);
                    await _customerService.UpdateCustomerAsync(customer);
                }



                return Json(new { redirect = Url.RouteUrl("CheckoutOnePage") });

            }
            catch (Exception exc)
            {
                var msg = "Erron on removing gift cart";
                await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }



        }

        [HttpPost]
        public async Task<IActionResult> QopcConfirmOrder(bool isPreOrder = false)
        {

            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                //validation
                var cart = await _shoppingCartService.GetShoppingCartAsync(
                                    customer,
                                    ShoppingCartType.ShoppingCart,
                                    (await _storeContext.GetCurrentStoreAsync()).Id);

                if (!cart.Any())
                    return Json(new { redirect = Url.RouteUrl("ShoppingCart") });


                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });


                //prevent 2 orders being placed within an X seconds time frame
                if (!await IsMinimumOrderPlacementIntervalValidAsync(customer))
                    return Json(new { success = 0, message = await _localizationService.GetResourceAsync("Checkout.MinOrderPlacementInterval") });

                //place order
                var processPaymentRequest = await HttpContext.Session.GetAsync<ProcessPaymentRequest>("OrderPaymentInfo");
                if (processPaymentRequest == null)
                {
                    //Check whether payment workflow is required
                    if (await _orderProcessingService.IsPaymentWorkflowRequiredAsync(cart))
                    {
                        return Json(new { success = 0, message = "Insert the payment method detail" });
                    }
                    else
                        processPaymentRequest = new ProcessPaymentRequest();
                }
              await  _paymentService.GenerateOrderGuidAsync(processPaymentRequest);

                processPaymentRequest.StoreId = (await _storeContext.GetCurrentStoreAsync()).Id;
                processPaymentRequest.CustomerId = customer.Id;

                processPaymentRequest.PaymentMethodSystemName = await _genericAttributeService.GetAttributeAsync<string>(customer,
                    DoJoinCustomerDefaults.SelectedPaymentMethodAttribute,
                     ( await _storeContext.GetCurrentStoreAsync()).Id);

                var placeOrderResult = await _orderProcessingService.PlaceOrderAsync(processPaymentRequest);
                if (placeOrderResult.Errors.Count > 0)
                {
                    string msg = "";
                    foreach (var error in placeOrderResult.Errors)
                    {
                        msg = msg + " " + error.ToString();
                    }

                    return Json(new { success = 0, message = msg });
                }


                //error
                var confirmOrderModel = new CheckoutConfirmModel();
                foreach (var error in placeOrderResult.Errors)
                    confirmOrderModel.Warnings.Add(error);


                return Json(new { success = 0, message = confirmOrderModel.Warnings });


            }
            catch (Exception exc)
            {
                var msg = "Error during place order";
                await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { success = 0, message = msg });
            }
        }

        public async Task<IActionResult> QOpcCompleteRedirectionPayment()
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (await _customerService.IsGuestAsync(customer) && !_orderSettings.AnonymousCheckoutAllowed)
                    return Json(new { success = 0, message = "Anonymous checkout is not allowed" });


                //get the order
                var order = (await _orderService.SearchOrdersAsync(storeId: ( await _storeContext.GetCurrentStoreAsync()).Id,
                customerId: customer.Id, pageSize: 1))
                    .FirstOrDefault();

                if (order == null)
                    return Json(new { redirect = Url.RouteUrl("HomePage") });

                var paymentMethod = await _paymentPluginManager.LoadPluginBySystemNameAsync(order.PaymentMethodSystemName, await _workContext.GetCurrentCustomerAsync(), (await _storeContext.GetCurrentStoreAsync()).Id);

                if (paymentMethod == null)
                    return Json(new { redirect = Url.RouteUrl("HomePage") });

                if (paymentMethod.PaymentMethodType != PaymentMethodType.Redirection)
                    return Json(new { redirect = Url.RouteUrl("HomePage") });


                //Redirection will not work on one page checkout page because it's AJAX request.
                //That's why we process it here
                var postProcessPaymentRequest = new PostProcessPaymentRequest
                {
                    Order = order
                };

                await _paymentService.PostProcessPaymentAsync(postProcessPaymentRequest);

                if (_webHelper.IsRequestBeingRedirected || _webHelper.IsPostBeingDone)
                {
                    //redirection or POST has been done in PostProcessPayment
                    return Json(new { success = 0, message = "Redirected" });

                }

                //if no redirection has been done (to a third-party payment page)
                //theoretically it's not possible
                return Json(new { redirect = Url.RouteUrl("CheckoutCompleted", new { orderId = order.Id }) });

            }
            catch (Exception exc)
            {
                var msg = "Error when payemnt gateway connection ";
                await _logger.ErrorAsync(msg, exc, await _workContext.GetCurrentCustomerAsync());
                return Json(new { redirect = Url.RouteUrl("CustomerOrders") });

            }
        }
    }
}