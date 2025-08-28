using DoJoin.Core;
using DoJoin.Services.Common;
using DoJoin.Services.Configuration;
using DoJoin.Services.Localization;
using DoJoin.Services.Plugins;


namespace DoJoin.Plugin.Seo.SmartSitemap
{
    public class SmartSitemapPlugin : BasePlugin, IMiscPlugin
    {

        private readonly IWebHelper _webHelper;
        private readonly ILocalizationService _localizationService;
        private readonly ISettingService _settingService;

        //public override string PluginDirectoryName => "Theme.FaraPayam";
        public SmartSitemapPlugin(
            IWebHelper webHelper,
            ILocalizationService localizationService,
            ISettingService settingService
            )
        {
            _webHelper = webHelper;
            _localizationService = localizationService;
            _settingService = settingService;
        }
        /// <summary>
        /// Gets a configuration page URL
        /// </summary>
        public override string GetConfigurationPageUrl()
        {
            return _webHelper.GetStoreLocation() + $"Admin/SmartSitemap/Configure";

        }

        /// <summary>
        /// Install plugin
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public override async Task InstallAsync()
        {
            //settings
            var settings = new SmartSitemapSettings();

            await _settingService.SaveSettingAsync(settings);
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

            //settings
             await _settingService.DeleteSettingAsync<SmartSitemapSettings>();

             await base.UninstallAsync();
        }

    }

}
