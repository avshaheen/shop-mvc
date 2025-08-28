using DoJoin.Core;
using DoJoin.Plugin.Seo.SmartSitemap.Helpers;
using DoJoin.Services.Configuration;
using DoJoin.Services.Messages;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace DoJoin.Plugin.Seo.SmartSitemap.Middlewares
{
    public class MiddlewaresMiddleware
    {
        private RequestDelegate _nextDelegate;

        public MiddlewaresMiddleware(RequestDelegate nextDelegate)
        {
            _nextDelegate = nextDelegate;
        }

        public async Task Invoke(HttpContext _httpContext,
            IStoreContext _storeContext,
            ISettingService _settingService
            )
        {
            if (await SettingsHelper.IsPluginEnabledAsync(_settingService, (await _storeContext.GetCurrentStoreAsync()).Id))
            {
                var httpContextResponse = _httpContext.Response;
                var request = _httpContext.Request;
                string requestPath = System.Web.HttpUtility.UrlDecode(request.Path);

                if (requestPath.Equals("/sitemap.xml",StringComparison.OrdinalIgnoreCase))
                {
                    httpContextResponse.StatusCode = 301;
                    httpContextResponse.Redirect("/sitemap_index.xml", true);

                } else
                    await _nextDelegate(_httpContext);
            }
            else
                await _nextDelegate(_httpContext);
        }
    }
}
