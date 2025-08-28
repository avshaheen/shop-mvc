using DoJoin.Core.Infrastructure;
using DoJoin.Plugin.Seo.SmartSitemap.Middlewares;
using DoJoin.Plugin.Seo.SmartSitemap.Seo;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DoJoin.Plugin.Seo.SmartSitemap.Infrastructure
{
    public class PluginStartup : IDoJoinStartup
    {
        /// <summary>
        /// Configure the using of added middleware
        /// </summary>
        /// <param name="application">Builder for configuring an application's request pipeline</param>
        public void Configure(IApplicationBuilder application)
        {
            application.UseMiddleware<MiddlewaresMiddleware>();
        }

        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ISitemapGenerator, SitemapGenerator>();
        }

        /// <summary>
        /// Gets order of this startup configuration implementation
        /// </summary>
        public int Order => 502;
    }
}