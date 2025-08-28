using DoJoin.Core;
using DoJoin.Services.Localization;
using DoJoin.Services.Plugins;


namespace DoJoin.Plugin.Widgets.QuickOnePageCheckout
{
    public class QuickOnePageCheckoutWidgetPlugin : BasePlugin
    {

        private readonly ILocalizationService _localizationService;

        public QuickOnePageCheckoutWidgetPlugin(
            ILocalizationService localizationService
            )
        {
            _localizationService = localizationService;

        }


        /// <summary>
        /// Gets a configuration page URL
        /// </summary>
        public override string GetConfigurationPageUrl()
        {
            return null;

        }

        /// <summary>
        /// Install plugin
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public override async Task InstallAsync()
        {
            //settings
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
        public bool HideInWidgetList => true;

    
    }

}
