using DoJoin.Web.Framework;
using DoJoin.Web.Framework.Mvc.Routing;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace DoJoin.Plugin.Seo.SmartSitemap.Infrastructure
{
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute("SitemapIndex", $"sitemap_index.xml", new { controller = "SmartSitemap", action = "SitemapIndex" });

            endpointRouteBuilder.MapControllerRoute("ProductsSitemap", $"products-sitemap.xml", new { controller = "SmartSitemap", action = "ProductsSitemap" });
            endpointRouteBuilder.MapControllerRoute("BlogSitemap", $"blog-sitemap.xml", new { controller = "SmartSitemap", action = "BlogSitemap" });
            endpointRouteBuilder.MapControllerRoute("ProductCatsSitemap", $"product-cat-sitemap.xml", new { controller = "SmartSitemap", action = "ProductCatsSitemap" });
            endpointRouteBuilder.MapControllerRoute("NewsSitemap", $"news-sitemap.xml", new { controller = "SmartSitemap", action = "NewsSitemap" });
            endpointRouteBuilder.MapControllerRoute("TopicsSitemap", $"topics-sitemap.xml", new { controller = "SmartSitemap", action = "TopicsSitemap" });
            endpointRouteBuilder.MapControllerRoute("BrandsSitemap", $"brands-sitemap.xml", new { controller = "SmartSitemap", action = "BrandsSitemap" });
            endpointRouteBuilder.MapControllerRoute("ActivitiesSitemap", $"activity-sitemap.xml", new { controller = "SmartSitemap", action = "ActivitiesSitemap" });
            endpointRouteBuilder.MapControllerRoute("ActivitiesCategoriesSitemap", $"activities-category-sitemap.xml", new { controller = "SmartSitemap", action = "ActivitiesCategoriesSitemap" });

        }

        /// <summary>
        /// Gets a priority of route provider
        /// </summary>
        public int Priority => 0;
    }
}
