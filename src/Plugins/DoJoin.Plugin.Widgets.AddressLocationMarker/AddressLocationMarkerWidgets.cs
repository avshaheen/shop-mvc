using DoJoin.Core;
using DoJoin.Core.Domain.Shipping;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Components;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Factories;
using DoJoin.Services.Cms;
using DoJoin.Services.Configuration;
using DoJoin.Services.Localization;
using DoJoin.Services.Logging;
using DoJoin.Services.Plugins;
using DoJoin.Services.Shipping;
using DoJoin.Services.Shipping.Tracking;
using DoJoin.Web.Framework.Infrastructure;
using DoJoin.Web.Framework.Menu;
using GeoAPI.Geometries;
using Microsoft.AspNetCore.Routing;
using NetTopologySuite.Geometries;
using System.Reflection.Metadata;


namespace DoJoin.Plugin.Widgets.AddressLocationMarker
{
    public class AddressLocationMarkerWidgets : BasePlugin, IWidgetPlugin, IAdminMenuPlugin, IShippingRateComputationMethod
    {
        private readonly IWebHelper _webHelper;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly ILocalizationService _localizationService;
        private readonly IWorkContext _workContext;
        private readonly IShippingService _shippingService;
        private readonly IMarkerLimitationModelFactory _markerLimitationModelFactory;
        private readonly ILogger _logger;

        public AddressLocationMarkerWidgets(
            IWebHelper webHelper,
            ISettingService settingService,
             IStoreContext storeContext,
             ILocalizationService localizationService,
             IWorkContext workContext,
             IShippingService shippingService,
             IMarkerLimitationModelFactory markerLimitationModelFactory,
             ILogger logger

            )
        {
            _webHelper = webHelper;
            _settingService = settingService;
            _storeContext = storeContext;
            _localizationService = localizationService;
            _workContext = workContext;
            _shippingService = shippingService;
            _markerLimitationModelFactory = markerLimitationModelFactory;
            _logger = logger;
        }

        public async Task<IList<string>> GetMyWidgetZonesAsync()
        {
            var FrontEndAddressModel = string.Empty;
            var BackEndAddressModel = string.Empty;
            var RegisterFormModel = string.Empty;

            AddressLocationMarkerSettings settings = await _settingService.LoadSettingAsync<AddressLocationMarkerSettings>();

            if (!string.IsNullOrEmpty(settings.FrontEndAddressModel))
                FrontEndAddressModel = settings.FrontEndAddressModel;

            if (!string.IsNullOrEmpty(settings.BackEndAddressModel))
                BackEndAddressModel = settings.BackEndAddressModel;


            RegisterFormModel = PublicWidgetZones.RegisterFormBottom;
            return new[] { FrontEndAddressModel, BackEndAddressModel, RegisterFormModel };

        }
        /// <summary>
        /// Gets widget zones where this widget should be rendered
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the widget zones
        /// </returns>
        public async Task<IList<string>> GetWidgetZonesAsync()
        {
            return await GetMyWidgetZonesAsync();
        }
        /// <summary>
        /// Gets a configuration page URL
        /// </summary>
        public override string GetConfigurationPageUrl()
        {
            return _webHelper.GetStoreLocation() + $"Admin/AddressLocationMarker/Configure";

        }
        // <summary>
        /// Gets a name of a view component for displaying widget
        /// </summary>
        /// <param name="widgetZone">Name of the widget zone</param>
        /// <returns>View component name</returns>
        public Type GetWidgetViewComponent(string widgetZone)
        {
            switch (widgetZone)
            {
                case "address_bottom": return typeof(Account_Address_Fields_AddressLocationMarkerView);
                case "admin_address_fields": return typeof(Admin_Address_Fields_AddressLocationMarkerView);
                case "RegisterForm_Bottom": return typeof(RegisterForm_Bottom_AddressLocationMarkerView);
                default: return typeof(Account_Address_Fields_AddressLocationMarkerView);
            }
        }

        /// <summary>
        /// Install plugin
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public override async Task InstallAsync()
        {

            var ResourceFile = CommonHelper.GetPluginResourceFileName(PluginSettings.PluginDirectoryName);
            await _localizationService.InstallResources(ResourceFile);

            //load settings for a chosen store scope
            var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
            var Settings = await _settingService.LoadSettingAsync<AddressLocationMarkerSettings>(storeScope);

            Settings.BackEndAddressModel = AdminWidgetZones.AddressFields;
            Settings.FrontEndAddressModel = PublicWidgetZones.AddressBottom;
            Settings.LastZoom = 8;

            await _settingService.SaveSettingAsync(Settings, storeScope);
            //now clear settings cache
            await _settingService.ClearCacheAsync();

            await base.InstallAsync();

        }

        /// <summary>
        /// Uninstall plugin
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public override async Task UninstallAsync()
        {
            //locales
            await _localizationService.UninstallResources(CommonHelper.GetPluginResourceFileName(PluginSettings.PluginDirectoryName));

            await base.UninstallAsync();
        }
        public async Task ManageSiteMapAsync(SiteMapNode rootNode)
        {
            if (await _workContext.GetCurrentVendorAsync() == null)
            {

                var ConfigurationtNode = rootNode.ChildNodes.FirstOrDefault(x => x.SystemName == "Configuration");

                if ((await _workContext.GetCurrentVendorAsync()) == null)
                {
                    var item1 = new SiteMapNode
                    {
                        SystemName = "AddressLocationMarker.MarkerLimitation.Title",
                        Title = await _localizationService.GetResourceAsync("DoJoin.Plugin.Widgets.AddressLocationMarker.MarkerLimitation.Title"),
                        ControllerName = "MarkerLimitation",
                        ActionName = "List",
                        Visible = true,
                        RouteValues = new RouteValueDictionary { { "area", "Admin" } },
                        IconClass = "far fa-dot-circle"
                    };
                    ConfigurationtNode.ChildNodes.Add(item1);
                }
            }
        }
        /// <summary>
        /// Gets a value indicating whether to hide this plugin on the widget list page in the admin area
        /// </summary>
        public bool HideInWidgetList => false;
        /// <summary>
        /// Get fixed rate
        /// </summary>
        /// <param name="shippingMethodId">Shipping method ID</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the rate
        /// </returns>
        private decimal GetRate(int shippingMethodId)
        {
            // return await _settingService.GetSettingByKeyAsync<decimal>(string.Format(FixedByWeightByTotalDefaults.FixedRateSettingsKey, shippingMethodId));
            return 0;
        }
        /// <summary>
        ///  Gets available shipping options
        /// </summary>
        /// <param name="getShippingOptionRequest">A request for getting shipping options</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the represents a response of getting shipping rate options
        /// </returns>
        public async Task<GetShippingOptionResponse> GetShippingOptionsAsync(GetShippingOptionRequest getShippingOptionRequest)
        {
            if (getShippingOptionRequest == null)
                throw new ArgumentNullException(nameof(getShippingOptionRequest));

            var response = new GetShippingOptionResponse();

            if (getShippingOptionRequest.Items == null || !getShippingOptionRequest.Items.Any())
            {
                response.AddError("No shipment items");
                return response;
            }
            if (getShippingOptionRequest.ShippingAddress != null &&
               getShippingOptionRequest.ShippingAddress.Latitude.HasValue &&
               getShippingOptionRequest.ShippingAddress.Longitude.HasValue
               )
            {
                var MarkerLimitationList = await _markerLimitationModelFactory.PrepareMarkerLimitationListAsync();

                foreach (var mar in MarkerLimitationList.OrderBy(m => m.Id))
                {
                    if (mar.Points.Count > 2)
                    {
                        var marker = mar.Points;
                        try
                        {
                            marker.Add(marker.FirstOrDefault());
                            var coordinate = marker.Select(m => new Coordinate()
                            {
                                X = Convert.ToDouble(m.Longitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US")),
                                Y = Convert.ToDouble(m.Latitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US")),
                            }).ToArray();

                            var geoFactory = new NetTopologySuite.Geometries.Prepared.PreparedGeometryFactory();

                            var polygon = Geometry.DefaultFactory.CreatePolygon(coordinate);
                            var preparedGeometry = geoFactory.Create(polygon);


                            var isInside = preparedGeometry.Contains(Geometry.DefaultFactory.CreatePoint(
                                new Coordinate(Convert.ToDouble(getShippingOptionRequest.ShippingAddress.Longitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US")),
                                Convert.ToDouble(getShippingOptionRequest.ShippingAddress.Latitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US")))));

                            //detect marker
                            if (isInside && mar.ShippingMethodId > 0)
                            {
                                //shipping rate calculation by fixed rate
                                var restrictByCountryId = getShippingOptionRequest.ShippingAddress?.CountryId;
                                response.ShippingOptions =
                                    await (await _shippingService.GetAllShippingMethodsAsync(restrictByCountryId)).Where(s => s.Id == mar.ShippingMethodId)
                                    .SelectAwait(async shippingMethod => new ShippingOption
                                    {
                                        Name = await _localizationService.GetLocalizedAsync(shippingMethod, x => x.Name),
                                        Description = await _localizationService.GetLocalizedAsync(shippingMethod, x => x.Description),
                                        Rate = mar.OrderShippingExclTaxValue,
                                        TransitDays = 0
                                    }).ToListAsync();
                            }

                        }
                        catch (Exception e)
                        {
                            await _logger.ErrorAsync("addresslocation marker widget GetShippingOptionsAsync Error", e);
                        }
                    }

                }
            }
            response.ShippingOptions = response.ShippingOptions.Distinct().ToList();

            return response;
        }

        /// <summary>
        /// Gets fixed shipping rate (if shipping rate computation method allows it and the rate can be calculated before checkout).
        /// </summary>
        /// <param name="getShippingOptionRequest">A request for getting shipping options</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the fixed shipping rate; or null in case there's no fixed shipping rate
        /// </returns>
        public async Task<decimal?> GetFixedRateAsync(GetShippingOptionRequest getShippingOptionRequest)
        {
            if (getShippingOptionRequest == null)
                throw new ArgumentNullException(nameof(getShippingOptionRequest));


            if (getShippingOptionRequest.ShippingAddress != null &&
                getShippingOptionRequest.ShippingAddress.Latitude.HasValue &&
                getShippingOptionRequest.ShippingAddress.Longitude.HasValue
                )
            {
                var MarkerLimitationList = await _markerLimitationModelFactory.PrepareMarkerLimitationListAsync();

                foreach (var mar in MarkerLimitationList.OrderBy(m => m.Id))
                {
                    if (mar.Points.Count > 2)
                    {
                        var marker = mar.Points;
                        try
                        {
                            marker.Add(marker.FirstOrDefault());
                            var coordinate = marker.Select(m => new Coordinate()
                            {
                                X = Convert.ToDouble(m.Longitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US")),
                                Y = Convert.ToDouble(m.Latitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US")),
                            }).ToArray();

                            var geoFactory = new NetTopologySuite.Geometries.Prepared.PreparedGeometryFactory();

                            var polygon = Geometry.DefaultFactory.CreatePolygon(coordinate);
                            var preparedGeometry = geoFactory.Create(polygon);


                            var isInside = preparedGeometry.Contains(Geometry.DefaultFactory.CreatePoint(
                                new Coordinate(Convert.ToDouble(getShippingOptionRequest.ShippingAddress.Longitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US")),
                                Convert.ToDouble(getShippingOptionRequest.ShippingAddress.Latitude, System.Globalization.CultureInfo.CreateSpecificCulture("en-US")))));

                            //detect marker
                            if (isInside && mar.ShippingMethodId > 0)
                            {
                                return mar.OrderShippingExclTaxValue;
                            }
                            return null;
                        }
                        catch (Exception e)
                        {
                            await _logger.ErrorAsync("addresslocation marker widget GetFixedRateAsync Error", e);
                            return null;
                        }
                    }

                }
                return null;

            }
            return null;
        }


        /// <summary>
        /// Get associated shipment tracker
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the shipment tracker
        /// </returns>
        public Task<IShipmentTracker> GetShipmentTrackerAsync()
        {
            return Task.FromResult<IShipmentTracker>(null);
        }

    }
}
