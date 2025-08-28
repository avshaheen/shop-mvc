using DoJoin.Core;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Domain;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Factories;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Models;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Service;
using DoJoin.Services.Catalog;
using DoJoin.Services.Configuration;
using DoJoin.Services.Customers;
using DoJoin.Services.Directory;
using DoJoin.Services.Helpers;
using DoJoin.Services.Localization;
using DoJoin.Services.Messages;
using DoJoin.Services.Orders;
using DoJoin.Services.Security;
using DoJoin.Services.Shipping;
using DoJoin.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using DoJoin.Web.Framework;
using DoJoin.Web.Framework.Controllers;
using DoJoin.Web.Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Controllers
{
    [Area(AreaNames.ADMIN)]
    [AuthorizeAdmin]
    [AutoValidateAntiforgeryToken]
    public class MarkerLimitationController : BasePluginController
    {
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;
        private readonly IOrderService _orderService;
        private readonly IReturnRequestService _returnRequestService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IOrderProcessingService _orderProcessingService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly ICurrencyService _currencyService;
        private readonly IUrlHelperFactory _urlHelperFactory;
        private readonly IActionContextAccessor _actionContextAccessor;
        private readonly IMarkerLimitationService _markerLimitationService;
        private readonly IMarkerLimitationModelFactory  _markerLimitationModelFactory;
        private readonly IShippingService _shippingService;

        public MarkerLimitationController(ILocalizationService localizationService,
            INotificationService notificationService,
            IPermissionService permissionService,
            ISettingService settingService,
            IStoreContext storeContext,
            IWorkContext workContext,
            ICustomerService customerService,
            IOrderService orderService,
            IReturnRequestService returnRequestService,
            IDateTimeHelper dateTimeHelper,
            IOrderProcessingService orderProcessingService,
            IPriceFormatter priceFormatter,
            ICurrencyService currencyService,
            IUrlHelperFactory urlHelperFactory,
            IActionContextAccessor actionContextAccessor,
            IMarkerLimitationService markerLimitationService,
            IMarkerLimitationModelFactory markerLimitationModelFactory,
            IShippingService shippingService
            )
        {
            _localizationService = localizationService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _settingService = settingService;
            _storeContext = storeContext;
            _workContext = workContext;
            _customerService = customerService;
            _orderService = orderService;
            _returnRequestService = returnRequestService;
            _dateTimeHelper = dateTimeHelper;
            _orderProcessingService = orderProcessingService;

            _priceFormatter = priceFormatter;
            _currencyService = currencyService;
            _urlHelperFactory = urlHelperFactory;
            _actionContextAccessor = actionContextAccessor;
            _markerLimitationService = markerLimitationService;
            _markerLimitationModelFactory = markerLimitationModelFactory;
            _shippingService = shippingService;
        }


        #region Methods
        public IActionResult Index()
        {
            return RedirectToAction("List");
        }
        public async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            return View(await _markerLimitationModelFactory.PrepareMarkerLimitationListAsync());
        }


        public async Task<IActionResult> Create()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            var shippingMethods = await _shippingService.GetAllShippingMethodsAsync();

            var model = new MarkerLimitationModel();

            //shipping methods
            foreach (var sm in shippingMethods)
                model.AvailableShippingMethods.Add(new SelectListItem { Text = sm.Name, Value = sm.Id.ToString() });

            model.AvailableShippingMethods.Add(new SelectListItem { Text = "-", Value = "0" });

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public async Task<IActionResult> Create(MarkerLimitationModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            var shippingMethods = await _shippingService.GetAllShippingMethodsAsync();


            //shipping methods
            foreach (var sm in shippingMethods)
                model.AvailableShippingMethods.Add(new SelectListItem { Text = sm.Name, Value = sm.Id.ToString() });

            model.AvailableShippingMethods.Add(new SelectListItem { Text = "-", Value = "0" });

            if (ModelState.IsValid)
            {
                var markerLimitation = model.ToEntity<MarkerLimitation>();

                await _markerLimitationService.InsertMarkerLimitationAsync(markerLimitation);

                return continueEditing ? RedirectToAction("Edit", new { id = markerLimitation.Id }) : RedirectToAction("List");
            }

            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            var markerLimitation = await _markerLimitationService.GetMarkerLimitationByIdAsync(id);
            if (markerLimitation == null)
                return RedirectToAction("List");


            var model = markerLimitation.ToModel<MarkerLimitationModel>();

            var shippingMethods = await _shippingService.GetAllShippingMethodsAsync();


            //shipping methods
            foreach (var sm in shippingMethods)
                model.AvailableShippingMethods.Add(new SelectListItem { Text = sm.Name, Value = sm.Id.ToString() });

            model.AvailableShippingMethods.Add(new SelectListItem { Text = "-", Value = "0" });

            var MarkerLimitationPoints = await _markerLimitationService.GetPointsByMarkerLimitationIdAsync(markerLimitation.Id);


            foreach (var point in MarkerLimitationPoints)
            {
                model.Points.Add(new MarkerLimitationPointsModel()
                {
                    Latitude = Convert.ToString(point.Latitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US")),
                    Longitude = Convert.ToString(point.Longitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US"))
                }
                    );
            }
            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        public virtual async Task<IActionResult> Edit(MarkerLimitationModel model, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            //try to get a stock Change with the specified id
            var markerLimitation = await _markerLimitationService.GetMarkerLimitationByIdAsync(model.Id);
            if (markerLimitation == null)
                return RedirectToAction("List");
            var shippingMethods = await _shippingService.GetAllShippingMethodsAsync();


            //shipping methods
            foreach (var sm in shippingMethods)
                model.AvailableShippingMethods.Add(new SelectListItem { Text = sm.Name, Value = sm.Id.ToString() });

            model.AvailableShippingMethods.Add(new SelectListItem { Text = "-", Value = "0" });

            if (ModelState.IsValid)
            {

                var markerLimitationEntity = model.ToEntity<MarkerLimitation>();

                await _markerLimitationService.UpdateMarkerLimitationAsync(markerLimitationEntity);


                if (!continueEditing)
                    return RedirectToAction("List");

                return RedirectToAction("Edit", new { id = markerLimitationEntity.Id });
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            var markerLimitation = await _markerLimitationService.GetMarkerLimitationByIdAsync(id);
            if (markerLimitation == null)
                return RedirectToAction("List");


            await _markerLimitationService.DeleteMarkerLimitationAsync(markerLimitation);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.ProductStockChange.Deleted"));
            return RedirectToAction("List");

        }  
        [HttpPost]
        public async Task<IActionResult> Addpoint(MarkerLimitationPointsModel model,int markerLimitationId, int lastZoom = 0)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            var markerLimitation = await _markerLimitationService.GetMarkerLimitationByIdAsync(markerLimitationId);
            if (markerLimitation == null)
                return Json(new { Result = false});

            var entity = new MarkerLimitationPoints();
            entity.MarkerLimitationId = markerLimitation.Id;

            entity.Latitude = Convert.ToDecimal(model.Latitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US"));
            entity.Longitude = Convert.ToDecimal(model.Longitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US"));

            if (lastZoom > 0)
            {
                //load settings for a chosen store scope
                var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
                var addressLocationMarkerSettings = await _settingService.LoadSettingAsync<AddressLocationMarkerSettings>(storeScope);

                addressLocationMarkerSettings.LastZoom = lastZoom;

                await _settingService.SaveSettingAsync(addressLocationMarkerSettings, x => x.LastZoom);

                //now clear settings cache
                await _settingService.ClearCacheAsync();
            }

            await _markerLimitationService.InsertMarkerLimitationPointsAsync(entity);

            return Json(new { Result = true });

        }

        [HttpPost]
        public async Task<IActionResult> SetZoom(int lastZoom = 0)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            if (lastZoom > 0)
            {
                //load settings for a chosen store scope
                var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
                var addressLocationMarkerSettings = await _settingService.LoadSettingAsync<AddressLocationMarkerSettings>(storeScope);

                addressLocationMarkerSettings.LastZoom = lastZoom;

                await _settingService.SaveSettingAsync(addressLocationMarkerSettings, x => x.LastZoom);

                //now clear settings cache
                await _settingService.ClearCacheAsync();
            }
            return Json(new { Result = true });

        }

        [HttpPost]
        public async Task<IActionResult> ResetPoints(int markerLimitationId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            var markerLimitation = await _markerLimitationService.GetMarkerLimitationByIdAsync(markerLimitationId);
            if (markerLimitation == null)
                return Json(new { Result = false });


            await _markerLimitationService.DeleteAllMarkerLimitationPointsAsync(markerLimitation.Id);

            return Json(new { Result = true });

        }



        #endregion
    }


}
