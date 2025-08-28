using DoJoin.Services.Configuration;
using System.Threading.Tasks;

namespace DoJoin.Plugin.Seo.SmartSitemap.Helpers
{
    public static class SettingsHelper
    {
        public static async Task<bool> IsPluginEnabledAsync(ISettingService settingService, int storeId)
        {
            var urlRedirectionSettings = await settingService.LoadSettingAsync<SmartSitemapSettings>(storeId);

            return urlRedirectionSettings.Enabled;
        }
    }
}
