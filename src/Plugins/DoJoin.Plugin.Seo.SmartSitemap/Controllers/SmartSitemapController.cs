using DoJoin.Core;
using DoJoin.Plugin.Seo.SmartSitemap.Models;
using DoJoin.Plugin.Seo.SmartSitemap.Seo;
using DoJoin.Services.Catalog;
using DoJoin.Services.Configuration;
using DoJoin.Services.Localization;
using DoJoin.Services.Messages;
using DoJoin.Services.Security;
using DoJoin.Services.Seo;
using DoJoin.Web.Framework;
using DoJoin.Web.Framework.Controllers;
using DoJoin.Web.Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Globalization;
using System.Text;
using System.Xml;

namespace DoJoin.Plugin.Seo.SmartSitemap.Controllers
{
    public class SmartSitemapController : BasePluginController
    {

        private readonly IStoreContext _storeContext;
        private readonly ISettingService _settingService;
        private readonly IPermissionService _permissionService;
        private readonly INotificationService _notificationService;
        private readonly ILocalizationService _localizationService;
        private readonly IActionContextAccessor _actionContextAccessor;
        private readonly ISitemapGenerator _sitemapGenerator;
        private readonly SmartSitemapSettings  _smartSitemapSettings;
        private readonly IProductService _productService;
        private readonly IUrlRecordService _urlRecordService;


        public SmartSitemapController(
            IStoreContext storeContext,
            ISettingService settingService,
            IPermissionService permissionService,
            INotificationService notificationService,
            ILocalizationService localizationService,
            IActionContextAccessor actionContextAccessor,
            ISitemapGenerator sitemapGenerator,
            SmartSitemapSettings smartSitemapSettings,
            IProductService productService,
            IUrlRecordService urlRecordService
 )
        {
            _storeContext=storeContext;
            _settingService = settingService;
            _permissionService = permissionService;
            _notificationService = notificationService;
            _localizationService = localizationService;
            _actionContextAccessor = actionContextAccessor;
            _sitemapGenerator = sitemapGenerator;
            _smartSitemapSettings = smartSitemapSettings;
            _productService = productService;
            _urlRecordService = urlRecordService;
        }
        #region url

        /// <summary>
        /// Write sitemap
        /// </summary>
        /// <param name="writer">XML stream writer</param>
        /// <param name="sitemapUrl">Sitemap URL</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task WriteSitemapUrlAsync(XmlTextWriter writer, SitemapUrl sitemapUrl, bool isSub)
        {
            if (string.IsNullOrEmpty(sitemapUrl.Location))
                return;

            if (!isSub)
            {
                writer.WriteStartElement("sitemap");
            }
            else
            {
                writer.WriteStartElement("url");

            }
            var loc = await XmlHelper.XmlEncodeAsync(sitemapUrl.Location);
            writer.WriteElementString("loc", loc);


            //// Add Image for Future
            //writer.WriteStartElement("image", "image", "http://www.google.com/schemas/sitemap-image/1.1");
            //writer.WriteElementString("image", "loc", "http://www.google.com/schemas/sitemap-image/1.1", "https://example.com/images/image1.jpg");
            //writer.WriteElementString("image", "caption", "http://www.google.com/schemas/sitemap-image/1.1", "A sample caption");
            //writer.WriteElementString("image", "title", "http://www.google.com/schemas/sitemap-image/1.1", "Image Title");
            //writer.WriteEndElement();
            //// </image:image>


            //write all related url
            foreach (var alternate in sitemapUrl.AlternateLocations)
            {
                if (string.IsNullOrEmpty(alternate))
                    continue;

                //extract seo code
                var altLoc = await XmlHelper.XmlEncodeAsync(alternate);
                var altLocPath = new Uri(altLoc).PathAndQuery;
                var (_, lang) = await altLocPath.IsLocalizedUrlAsync(_actionContextAccessor.ActionContext.HttpContext.Request.PathBase, true);

                if (string.IsNullOrEmpty(lang?.UniqueSeoCode))
                    continue;


                writer.WriteStartElement("xhtml:link");
                writer.WriteAttributeString("rel", "alternate");
                writer.WriteAttributeString("hreflang", lang.UniqueSeoCode);
                writer.WriteAttributeString("href", altLoc);

                writer.WriteEndElement();
            }

            writer.WriteElementString("lastmod", sitemapUrl.UpdatedOn.ToString(DoJoinSeoDefaults.SitemapDateFormat, CultureInfo.InvariantCulture));
            writer.WriteEndElement();

        }
        /// <summary>
        /// Write sitemap file into the stream
        /// </summary>
        /// <param name="stream">Stream</param>
        /// <param name="sitemapUrls">List of sitemap URLs</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task WriteSitemapAsync(Stream stream, IList<SitemapUrl> sitemapUrls,bool isSub)
        {
            await using var writer = new XmlTextWriter(stream, Encoding.UTF8)
            {
                Formatting = Formatting.Indented
            };
            writer.WriteStartDocument();

            writer.WriteProcessingInstruction("xml-stylesheet", $"type=\"text/xsl\" href=\"//{Request.Host}/Plugins/Seo.SmartSitemap/Content/main-sitemap.xsl\"");

            if (!isSub)
            {
                writer.WriteStartElement("sitemapindex");
                writer.WriteAttributeString("xmlns", "http://www.sitemaps.org/schemas/sitemap/0.9");
            }
            else
            {

                writer.WriteStartElement("urlset");
                writer.WriteAttributeString("xmlns", "http://www.sitemaps.org/schemas/sitemap/0.9");
                writer.WriteAttributeString("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
                writer.WriteAttributeString("xmlns:xhtml", "http://www.w3.org/1999/xhtml");
                writer.WriteAttributeString("xsi:schemaLocation", "http://www.sitemaps.org/schemas/sitemap/0.9 http://www.sitemaps.org/schemas/sitemap/0.9/sitemap.xsd");

            }
            //write URLs from list to the sitemap
            foreach (var sitemapUrl in sitemapUrls)
            {
                //write base url
                await WriteSitemapUrlAsync(writer, sitemapUrl, isSub);

                //write all alternate url if exists
                if (isSub)
                foreach (var alternate in sitemapUrl.AlternateLocations
                    .Where(p => !p.Equals(sitemapUrl.Location, StringComparison.InvariantCultureIgnoreCase)))
                {
                    await WriteSitemapUrlAsync(writer, new SitemapUrl(alternate, sitemapUrl), isSub);
                }
            }

            writer.WriteEndElement();
        }
        protected virtual async Task<ContentResult> PrepareSiteMapAsync(List<SitemapUrl> sitemapUrls, bool isSub=false)
        {
            await using var stream = new MemoryStream();

            //split URLs into separate lists based on the max size 
            var sitemaps = sitemapUrls
                .Select((url, index) => new { Index = index, Value = url })
                .GroupBy(group => group.Index / DoJoinSeoDefaults.SitemapMaxUrlNumber)
                .Select(group => group
                    .Select(url => url.Value)
                    .ToList()).ToList();

            if (!sitemaps.Any())
                return Content("", "text/xml");


            //otherwise generate a standard sitemap
            await WriteSitemapAsync(stream, sitemaps.First(), isSub);

            var result = Encoding.UTF8.GetString(stream.ToArray());
            return Content(result, "text/xml");
        }
        #endregion
        #region Methods
        [AuthorizeAdmin]
        [AutoValidateAntiforgeryToken]
        [Area(AreaNames.ADMIN)]
        public async Task<IActionResult> Configure()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            //load settings for a chosen store scope
            var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
            var smartSitemapSettings = await _settingService.LoadSettingAsync<SmartSitemapSettings>(storeScope);

            var model = new ConfigurationModel
            {
                Enabled = smartSitemapSettings.Enabled,
                ShowProducts = smartSitemapSettings.ShowProducts,
                ShowBlogPosts = smartSitemapSettings.ShowBlogPosts,
                ShowProductCategories = smartSitemapSettings.ShowProductCategories,
                ShowNews = smartSitemapSettings.ShowNews,
                ShowTopics = smartSitemapSettings.ShowTopics,
                ShowBrands = smartSitemapSettings.ShowBrands,
                ShowActivities = smartSitemapSettings.ShowActivities,
                ShowActivitiesCategories = smartSitemapSettings.ShowActivitiesCategories,
                ActiveStoreScopeConfiguration = storeScope
            };

            if (storeScope <= 0)
                return View($"~/Plugins/{PluginSettings.PluginDirectoryName}/Views/SmartSitemap/Configure.cshtml", model);

            model.Enabled_OverrideForStore = await _settingService.SettingExistsAsync(smartSitemapSettings, x => x.Enabled, storeScope);
            model.ShowProducts_OverrideForStore = await _settingService.SettingExistsAsync(smartSitemapSettings, x => x.ShowProducts, storeScope);
            model.ShowBlogPosts_OverrideForStore = await _settingService.SettingExistsAsync(smartSitemapSettings, x => x.ShowBlogPosts, storeScope);
            model.ShowProductCategories_OverrideForStore = await _settingService.SettingExistsAsync(smartSitemapSettings, x => x.ShowProductCategories, storeScope);
            model.ShowNews_OverrideForStore = await _settingService.SettingExistsAsync(smartSitemapSettings, x => x.ShowNews, storeScope);
            model.ShowBrands_OverrideForStore = await _settingService.SettingExistsAsync(smartSitemapSettings, x => x.ShowBrands, storeScope);
            model.ShowTopics_OverrideForStore = await _settingService.SettingExistsAsync(smartSitemapSettings, x => x.ShowTopics, storeScope);
            model.ShowActivities_OverrideForStore = await _settingService.SettingExistsAsync(smartSitemapSettings, x => x.ShowActivities, storeScope);
            model.ShowActivitiesCategories_OverrideForStore = await _settingService.SettingExistsAsync(smartSitemapSettings, x => x.ShowProductCategories, storeScope);

            return View($"~/Plugins/{PluginSettings.PluginDirectoryName}/Views/SmartSitemap/Configure.cshtml", model);


        }

        [HttpPost]
        [AuthorizeAdmin]
        [Area(AreaNames.ADMIN)]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Configure(ConfigurationModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageSettings))
                return AccessDeniedView();

            if (!ModelState.IsValid)
                return await Configure();

            //load settings for a chosen store scope
            var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
            var smartSitemapSettings = await _settingService.LoadSettingAsync<SmartSitemapSettings>(storeScope);

            //save settings
            smartSitemapSettings.Enabled = model.Enabled;
            smartSitemapSettings.ShowProducts = model.ShowProducts;
            smartSitemapSettings.ShowProductCategories = model.ShowProductCategories;
            smartSitemapSettings.ShowNews = model.ShowNews;
            smartSitemapSettings.ShowBlogPosts = model.ShowBlogPosts;
            smartSitemapSettings.ShowTopics = model.ShowTopics;
            smartSitemapSettings.ShowBrands = model.ShowBrands;
            smartSitemapSettings.ShowActivities = model.ShowActivities;
            smartSitemapSettings.ShowActivitiesCategories = model.ShowActivitiesCategories;

            /* We do not clear cache after each setting update.
             * This behavior can increase performance because cached settings will not be cleared 
             * and loaded from database after each update */
            await _settingService.SaveSettingOverridablePerStoreAsync(smartSitemapSettings, x => x.ShowProducts, model.ShowProducts_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(smartSitemapSettings, x => x.Enabled, model.Enabled_OverrideForStore, storeScope, false);
             await _settingService.SaveSettingOverridablePerStoreAsync(smartSitemapSettings, x => x.ShowProductCategories, model.ShowProductCategories_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(smartSitemapSettings, x => x.ShowNews, model.ShowNews_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(smartSitemapSettings, x => x.ShowBlogPosts, model.ShowBlogPosts_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(smartSitemapSettings, x => x.ShowTopics, model.ShowTopics_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(smartSitemapSettings, x => x.ShowBrands, model.ShowBrands_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(smartSitemapSettings, x => x.ShowActivities, model.ShowActivities_OverrideForStore, storeScope, false);
            await _settingService.SaveSettingOverridablePerStoreAsync(smartSitemapSettings, x => x.ShowActivitiesCategories, model.ShowActivitiesCategories_OverrideForStore, storeScope, false);

            //now clear settings cache
            await _settingService.ClearCacheAsync();

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

            return await Configure();
        }


        #endregion

        #region Sitemap actions

        [CheckLanguageSeoCode(ignore: true)]
        public async Task<IActionResult> SitemapIndex()
        {

            var sitemapUrls = new List<SitemapUrl>();

            if (_smartSitemapSettings.ShowProducts)
            {
                var productUpdateFreq = await _sitemapGenerator.GetProductUrlsAsync();
                if (productUpdateFreq != null)
                    if (productUpdateFreq.Any())
                        sitemapUrls.Add(await _sitemapGenerator.GetLocalizedSitemapUrlAsync("ProductsSitemap", dateTimeUpdatedOn: productUpdateFreq?.OrderByDescending(p => p.UpdatedOn)?.FirstOrDefault()?.UpdatedOn));

            }

            if (_smartSitemapSettings.ShowBlogPosts)
            {
                var blogPostUpdateFreq = await _sitemapGenerator.GetBlogPostUrlsAsync();
                if (blogPostUpdateFreq != null)
                    if (blogPostUpdateFreq.Any())
                        sitemapUrls.Add(await _sitemapGenerator.GetLocalizedSitemapUrlAsync("BlogSitemap", dateTimeUpdatedOn: blogPostUpdateFreq?.OrderByDescending(p => p.UpdatedOn)?.FirstOrDefault()?.UpdatedOn));
            }

            if (_smartSitemapSettings.ShowProductCategories)
            {
                var productCategoryeUpdateFreq = await _sitemapGenerator.GetCategoryUrlsAsync();

                if (productCategoryeUpdateFreq != null)
                    if (productCategoryeUpdateFreq.Any())
                        sitemapUrls.Add(await _sitemapGenerator.GetLocalizedSitemapUrlAsync("ProductCatsSitemap", dateTimeUpdatedOn: productCategoryeUpdateFreq?.OrderByDescending(p => p.UpdatedOn)?.FirstOrDefault()?.UpdatedOn));
            }

            if (_smartSitemapSettings.ShowTopics)
            {
                var topicUpdateFreq = await _sitemapGenerator.GetTopicUrlsAsync();
                if (topicUpdateFreq != null)
                    if (topicUpdateFreq.Any())
                        sitemapUrls.Add(await _sitemapGenerator.GetLocalizedSitemapUrlAsync("TopicsSitemap", dateTimeUpdatedOn: topicUpdateFreq?.OrderByDescending(p => p.UpdatedOn)?.FirstOrDefault()?.UpdatedOn));
            }

            if (_smartSitemapSettings.ShowNews)
            {
                var newsItemUpdateFreq = await _sitemapGenerator.GetNewsItemUrlsAsync();
                if (newsItemUpdateFreq != null)
                    if (newsItemUpdateFreq.Any())
                        sitemapUrls.Add(await _sitemapGenerator.GetLocalizedSitemapUrlAsync("NewsSitemap", dateTimeUpdatedOn: newsItemUpdateFreq?.OrderByDescending(p => p.UpdatedOn)?.FirstOrDefault()?.UpdatedOn));
            }

            if (_smartSitemapSettings.ShowBrands)
            {
                var brandsItemUpdateFreq = await _sitemapGenerator.GetManufacturerUrlsAsync();
                if (brandsItemUpdateFreq != null)
                    if (brandsItemUpdateFreq.Any())
                        sitemapUrls.Add(await _sitemapGenerator.GetLocalizedSitemapUrlAsync("BrandsSitemap", dateTimeUpdatedOn: brandsItemUpdateFreq?.OrderByDescending(p => p.UpdatedOn)?.FirstOrDefault()?.UpdatedOn));
            }

            if (_smartSitemapSettings.ShowActivities)
            {
                var sctivitiesUrls = await _sitemapGenerator.GetActivitiesUrlsAsync();
                if (sctivitiesUrls != null)
                    if (sctivitiesUrls.Any())
                        sitemapUrls.Add(await _sitemapGenerator.GetLocalizedSitemapUrlAsync("ActivitiesSitemap", dateTimeUpdatedOn: sctivitiesUrls?.OrderByDescending(p => p.UpdatedOn)?.FirstOrDefault()?.UpdatedOn));

            }

            if (_smartSitemapSettings.ShowActivitiesCategories)
            {
                var activityCatsUrls = await _sitemapGenerator.GetActivitiesCategoriesUrlsAsync();
                if (activityCatsUrls != null)
                    if (activityCatsUrls.Any())
                        sitemapUrls.Add(await _sitemapGenerator.GetLocalizedSitemapUrlAsync("ActivitiesCategoriesSitemap", dateTimeUpdatedOn: activityCatsUrls?.OrderByDescending(p => p.UpdatedOn)?.FirstOrDefault()?.UpdatedOn));
            }

            return await PrepareSiteMapAsync(sitemapUrls);

        }

        [CheckLanguageSeoCode(ignore: true)]
        public async Task<IActionResult> ProductsSitemap()
        {
            var sitemapUrls = await _sitemapGenerator.GetProductUrlsAsync() ;
            return await PrepareSiteMapAsync(sitemapUrls.ToList(), true);

        }

        [CheckLanguageSeoCode(ignore: true)]
        public async Task<IActionResult> BlogSitemap()
        {
            var sitemapUrls = await _sitemapGenerator.GetBlogPostUrlsAsync();
            return await PrepareSiteMapAsync(sitemapUrls.ToList(), true);
        }

        [CheckLanguageSeoCode(ignore: true)]
        public async Task<IActionResult> ProductCatsSitemap()
        {
            var sitemapUrls = await _sitemapGenerator.GetCategoryUrlsAsync();
            return await PrepareSiteMapAsync(sitemapUrls.ToList(), true);
        }

        [CheckLanguageSeoCode(ignore: true)]
        public async Task<IActionResult> NewsSitemap()
        {
            var sitemapUrls = await _sitemapGenerator.GetNewsItemUrlsAsync();
            return await PrepareSiteMapAsync(sitemapUrls.ToList(), true);
        }

        [CheckLanguageSeoCode(ignore: true)]
        public async Task<IActionResult> TopicsSitemap()
        {
            var sitemapUrls = await _sitemapGenerator.GetTopicUrlsAsync();
            return await PrepareSiteMapAsync(sitemapUrls.ToList(), true);
        }

        [CheckLanguageSeoCode(ignore: true)]
        public async Task<IActionResult> BrandsSitemap()
        {
            var sitemapUrls = await _sitemapGenerator.GetManufacturerUrlsAsync();
            return await PrepareSiteMapAsync(sitemapUrls.ToList(),true);
        }


        [CheckLanguageSeoCode(ignore: true)]
        public async Task<IActionResult> ActivitiesSitemap()
        {
            var sitemapUrls = await _sitemapGenerator.GetActivitiesUrlsAsync();
            return await PrepareSiteMapAsync(sitemapUrls.ToList(),true);
        }

        public async Task<IActionResult> ActivitiesCategoriesSitemap()
        {
            var sitemapUrls = await _sitemapGenerator.GetActivitiesCategoriesUrlsAsync();
            return await PrepareSiteMapAsync(sitemapUrls.ToList(), true);
        }


        #endregion

    }
}