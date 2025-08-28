using DoJoin.Core;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Models;
using DoJoin.Services.Catalog;
using DoJoin.Services.Configuration;
using DoJoin.Services.Customers;
using DoJoin.Services.Directory;
using DoJoin.Services.Helpers;
using DoJoin.Services.Localization;
using DoJoin.Services.Messages;
using DoJoin.Services.Orders;
using DoJoin.Services.Security;
using DoJoin.Web.Framework;
using DoJoin.Web.Framework.Controllers;
using DoJoin.Web.Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Controllers
{
    [Area(AreaNames.ADMIN)]
    [AuthorizeAdmin]
    [AutoValidateAntiforgeryToken]
    public class AddressLocationMarkerController : BasePluginController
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

        public AddressLocationMarkerController(ILocalizationService localizationService,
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
            IActionContextAccessor actionContextAccessor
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
        }
      
        public async Task<IActionResult> Configure()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            //load settings for a chosen store scope
            var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
            var settings = await _settingService.LoadSettingAsync<AddressLocationMarkerSettings>(storeScope);

            var model = new ConfigurationModel
            {
                BackEndAddressModel = settings.BackEndAddressModel,
                FrontEndAddressModel = settings.FrontEndAddressModel,
                DefaultLat = settings.DefaultLat,
                DefaultLng = settings.DefaultLng
            };

            if (storeScope > 0)
            {
                model.DefaultLat_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.DefaultLat, storeScope);
                model.DefaultLng_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.DefaultLng, storeScope);
      }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Configure(ConfigurationModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            //load settings for a chosen store scope
            var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
            var addressLocationMarkerSettings = await _settingService.LoadSettingAsync<AddressLocationMarkerSettings>(storeScope);



            addressLocationMarkerSettings.DefaultLat = model.DefaultLat;
            addressLocationMarkerSettings.DefaultLng = model.DefaultLng;
   

            /* We do not clear cache after each setting update.
             * This behavior can increase performance because cached settings will not be cleared 
             * and loaded from database after each update */
            await _settingService.SaveSettingOverridablePerStoreAsync(addressLocationMarkerSettings, x => x.DefaultLng, model.DefaultLng_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(addressLocationMarkerSettings, x => x.DefaultLat, model.DefaultLat_OverrideForStore, storeScope, false);
            
            //now clear settings cache
            await _settingService.ClearCacheAsync();

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

            return await Configure();
        }
    }
}
