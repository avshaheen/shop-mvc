using DoJoin.Core;
using DoJoin.Plugin.Widgets.AllInOne.Components;
using DoJoin.Plugin.Widgets.AllInOne.Services;
using DoJoin.Services.Cms;
using DoJoin.Services.Localization;
using DoJoin.Services.Plugins;
using DoJoin.Web.Framework.Menu;
using Microsoft.AspNetCore.Routing;
using SiteMapNode = DoJoin.Web.Framework.Menu.SiteMapNode;

namespace DoJoin.Plugin.Widgets.AllInOne
{
    public class AllInOneWidgets : BasePlugin, IWidgetPlugin, IAdminMenuPlugin
    {
        private readonly IWebHelper _webHelper;
        private readonly IAllInOneService _allInOneService;
        private readonly ILocalizationService _localizationService;

        public AllInOneWidgets(
            IWebHelper webHelper,
            IAllInOneService allInOneService,
            ILocalizationService localizationService
            )
        {
            _webHelper = webHelper;
            _allInOneService = allInOneService;
            _localizationService = localizationService;
        }

        public async Task ManageSiteMapAsync(SiteMapNode rootNode)
        {
            var item = new SiteMapNode
            {
                SystemName = "AllInOne",
                Title = await _localizationService.GetResourceAsync("Plugins.Widgets.AllInOne.AdminMenuText"),
                ControllerName = "WidgetsAllInOne",
                ActionName = "List",
                Visible = true,
                RouteValues = new RouteValueDictionary { { "area", "Admin" } },
                IconClass = "fas fa-cubes"
            };

            var contentManagementNode = rootNode.ChildNodes
                .FirstOrDefault(x => x.SystemName == "Content Management");

            if (contentManagementNode != null)
            {
                contentManagementNode.ChildNodes.Add(item);
            }
            else
            {
                rootNode.ChildNodes.Add(item);
            }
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
            return await _allInOneService.GetAllInOnesWidgetZonesAsync();
        }
        /// <summary>
        /// Gets a configuration page URL
        /// </summary>
        public override string GetConfigurationPageUrl()
        {
            return _webHelper.GetStoreLocation() + $"Admin/{PluginSettings.PluginDirectoryName}/Configure";

        }
        // <summary>
        /// Gets a name of a view component for displaying widget
        /// </summary>
        /// <param name="widgetZone">Name of the widget zone</param>
        /// <returns>View component name</returns>
        public Type GetWidgetViewComponent(string widgetZone)
        {
            return typeof(AllInOneWidgetsView);
        }

        /// <summary>
        /// Install plugin
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public override async Task InstallAsync()
        {

            var ResourceFile = CommonHelper.GetPluginResourceFileName(PluginSettings.PluginDirectoryName);
            await _localizationService.InstallResources(ResourceFile);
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

        /// <summary>
        /// Gets a value indicating whether to hide this plugin on the widget list page in the admin area
        /// </summary>
        public bool HideInWidgetList => false;


    }
}
