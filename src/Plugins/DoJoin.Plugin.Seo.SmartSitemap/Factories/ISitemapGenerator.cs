using DoJoin.Core.Configuration;
using DoJoin.Plugin.Seo.SmartSitemap.Models;
using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Plugin.Seo.SmartSitemap.Seo;

/// <summary>
/// Represents a sitemap generator
/// </summary>
public partial interface ISitemapGenerator
{
    Task<IEnumerable<SitemapUrl>> GetProductUrlsAsync();
    Task<IEnumerable<SitemapUrl>> GetBlogPostUrlsAsync();
    Task<IEnumerable<SitemapUrl>> GetCategoryUrlsAsync();
    Task<IEnumerable<SitemapUrl>> GetNewsItemUrlsAsync();
    Task<IEnumerable<SitemapUrl>> GetTopicUrlsAsync();
    Task<IEnumerable<SitemapUrl>> GetManufacturerUrlsAsync();
    /// <summary>
    /// Get activity URLs for the sitemap
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the sitemap URLs
    /// </returns>
   
    Task<IEnumerable<SitemapUrl>> GetActivitiesUrlsAsync();

    /// <summary>
    /// Get activity categories URLs for the sitemap
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the sitemap URLs
    /// </returns>
    Task<IEnumerable<SitemapUrl>> GetActivitiesCategoriesUrlsAsync();

    /// <summary>
    /// This will build an XML sitemap for better index with search engines.
    /// See http://en.wikipedia.org/wiki/Sitemaps for more information.
    /// </summary>
    /// <param name="id">Sitemap identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the sitemap.xml as string
    /// </returns>
    Task<string> GenerateAsync(int? id);

    /// <summary>
    /// Return localized urls
    /// </summary>
    /// <param name="routeName">Route name</param>
    /// <param name="getRouteParamsAwait">Lambda for route params object</param>
    /// <param name="dateTimeUpdatedOn">A time when URL was updated last time</param>
    /// <param name="updateFreq">How often to update url</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<SitemapUrl> GetLocalizedSitemapUrlAsync(string routeName,
        Func<int?, Task<object>> getRouteParamsAwait = null,
        DateTime? dateTimeUpdatedOn = null,
        UpdateFrequency updateFreq = UpdateFrequency.Weekly);
}
