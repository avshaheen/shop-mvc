using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using DoJoin.Core;
using DoJoin.Core.Caching;
using DoJoin.Core.Configuration;
using DoJoin.Core.Events;
using DoJoin.Core.Infrastructure;
using DoJoin.Data;
using DoJoin.Services.Affiliates;
using DoJoin.Services.Attributes;
using DoJoin.Services.Authentication;
using DoJoin.Services.Authentication.External;
using DoJoin.Services.Authentication.MultiFactor;
using DoJoin.Services.Blogs;
using DoJoin.Services.Caching;
using DoJoin.Services.Catalog;
using DoJoin.Services.Cms;
using DoJoin.Services.Common;
using DoJoin.Services.Configuration;
using DoJoin.Services.Customers;
using DoJoin.Services.Directory;
using DoJoin.Services.Discounts;
using DoJoin.Services.Events;
using DoJoin.Services.ExportImport;
using DoJoin.Services.Forums;
using DoJoin.Services.Gdpr;
using DoJoin.Services.Helpers;
using DoJoin.Services.Html;
using DoJoin.Services.Installation;
using DoJoin.Services.Localization;
using DoJoin.Services.Logging;
using DoJoin.Services.Media;
using DoJoin.Services.Media.RoxyFileman;
using DoJoin.Services.Messages;
using DoJoin.Services.News;
using DoJoin.Services.Orders;
using DoJoin.Services.Payments;
using DoJoin.Services.Plugins;
using DoJoin.Services.Plugins.Marketplace;
using DoJoin.Services.Polls;
using DoJoin.Services.ScheduleTasks;
using DoJoin.Services.Security;
using DoJoin.Services.Seo;
using DoJoin.Services.Shipping;
using DoJoin.Services.Shipping.Date;
using DoJoin.Services.Shipping.Pickup;
using DoJoin.Services.Stores;
using DoJoin.Services.Tax;
using DoJoin.Services.Themes;
using DoJoin.Services.Topics;
using DoJoin.Services.Vendors;
using DoJoin.Web.Framework.Factories;
using DoJoin.Web.Framework.Menu;
using DoJoin.Web.Framework.Mvc.Routing;
using DoJoin.Web.Framework.Themes;
using DoJoin.Web.Framework.UI;
using TaskScheduler = DoJoin.Services.ScheduleTasks.TaskScheduler;
using DoJoin.Services.Extend.Api;

namespace DoJoin.Web.Framework.Infrastructure;

/// <summary>
/// Represents the registering services on application startup
/// </summary>
public partial class DoJoinStartup : IDoJoinStartup
{
    /// <summary>
    /// Add and configure any of the middleware
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="configuration">Configuration of the application</param>
    public virtual void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        //file provider
        services.AddScoped<IDoJoinFileProvider, DoJoinFileProvider>();

        //web helper
        services.AddScoped<IWebHelper, WebHelper>();

        //user agent helper
        services.AddScoped<IUserAgentHelper, UserAgentHelper>();

        //plugins
        services.AddScoped<IPluginService, PluginService>();
        services.AddScoped<OfficialFeedManager>();

        //static cache manager
        var appSettings = Singleton<AppSettings>.Instance;
        var distributedCacheConfig = appSettings.Get<DistributedCacheConfig>();

        services.AddTransient(typeof(IConcurrentCollection<>), typeof(ConcurrentTrie<>));

        services.AddSingleton<ICacheKeyManager, CacheKeyManager>();
        services.AddScoped<IShortTermCacheManager, PerRequestCacheManager>();

        if (distributedCacheConfig.Enabled)
        {
            switch (distributedCacheConfig.DistributedCacheType)
            {
                case DistributedCacheType.Memory:
                    services.AddScoped<IStaticCacheManager, MemoryDistributedCacheManager>();
                    services.AddScoped<ICacheKeyService, MemoryDistributedCacheManager>();
                    break;
                case DistributedCacheType.SqlServer:
                    services.AddScoped<IStaticCacheManager, MsSqlServerCacheManager>();
                    services.AddScoped<ICacheKeyService, MsSqlServerCacheManager>();
                    break;
                case DistributedCacheType.Redis:
                    services.AddSingleton<IRedisConnectionWrapper, RedisConnectionWrapper>();
                    services.AddScoped<IStaticCacheManager, RedisCacheManager>();
                    services.AddScoped<ICacheKeyService, RedisCacheManager>();
                    break;
                case DistributedCacheType.RedisSynchronizedMemory:
                    services.AddSingleton<IRedisConnectionWrapper, RedisConnectionWrapper>();
                    services.AddSingleton<ISynchronizedMemoryCache, RedisSynchronizedMemoryCache>();
                    services.AddSingleton<IStaticCacheManager, SynchronizedMemoryCacheManager>();
                    services.AddScoped<ICacheKeyService, SynchronizedMemoryCacheManager>();
                    break;
            }

            services.AddSingleton<ILocker, DistributedCacheLocker>();
        }
        else
        {
            services.AddSingleton<ILocker, MemoryCacheLocker>();
            services.AddSingleton<IStaticCacheManager, MemoryCacheManager>();
            services.AddScoped<ICacheKeyService, MemoryCacheManager>();
        }

        //work context
        services.AddScoped<IWorkContext, WebWorkContext>();

        //store context
        services.AddScoped<IStoreContext, WebStoreContext>();

        //services
        services.AddScoped<IBackInStockSubscriptionService, BackInStockSubscriptionService>();
        //extend
        services.AddScoped<IApiHelper, ApiHelper>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICompareProductsService, CompareProductsService>();
        services.AddScoped<IRecentlyViewedProductsService, RecentlyViewedProductsService>();
        services.AddScoped<IManufacturerService, ManufacturerService>();
        services.AddScoped<IPriceFormatter, PriceFormatter>();
        services.AddScoped<IProductAttributeFormatter, ProductAttributeFormatter>();
        services.AddScoped<IProductAttributeParser, ProductAttributeParser>();
        services.AddScoped<IProductAttributeService, ProductAttributeService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICopyProductService, CopyProductService>();
        services.AddScoped<ISpecificationAttributeService, SpecificationAttributeService>();
        services.AddScoped<IProductTemplateService, ProductTemplateService>();
        services.AddScoped<ICategoryTemplateService, CategoryTemplateService>();
        services.AddScoped<IManufacturerTemplateService, ManufacturerTemplateService>();
        services.AddScoped<ITopicTemplateService, TopicTemplateService>();
        services.AddScoped<IProductTagService, ProductTagService>();
        services.AddScoped<IAddressService, AddressService>();
        services.AddScoped<IAffiliateService, AffiliateService>();
        services.AddScoped<IVendorService, VendorService>();
        services.AddScoped<ISearchTermService, SearchTermService>();
        services.AddScoped<IGenericAttributeService, GenericAttributeService>();
        services.AddScoped<IMaintenanceService, MaintenanceService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ICustomerRegistrationService, CustomerRegistrationService>();
        services.AddScoped<ICustomerReportService, CustomerReportService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IAclService, AclService>();
        services.AddScoped<IPriceCalculationService, PriceCalculationService>();
        services.AddScoped<IGeoLookupService, GeoLookupService>();
        services.AddScoped<ICountryService, CountryService>();
        services.AddScoped<ICurrencyService, CurrencyService>();
        services.AddScoped<IMeasureService, MeasureService>();
        services.AddScoped<IStateProvinceService, StateProvinceService>();
        services.AddScoped<IStoreService, StoreService>();
        services.AddScoped<IStoreMappingService, StoreMappingService>();
        services.AddScoped<IDiscountService, DiscountService>();
        services.AddScoped<ILocalizationService, LocalizationService>();
        services.AddScoped<ILocalizedEntityService, LocalizedEntityService>();
        services.AddScoped<ILanguageService, LanguageService>();
        services.AddScoped<IDownloadService, DownloadService>();
        services.AddScoped<IMessageTemplateService, MessageTemplateService>();
        services.AddScoped<IQueuedEmailService, QueuedEmailService>();
        services.AddScoped<INewsLetterSubscriptionService, NewsLetterSubscriptionService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<ICampaignService, CampaignService>();
        services.AddScoped<IEmailAccountService, EmailAccountService>();
        services.AddScoped<IWorkflowMessageService, WorkflowMessageService>();
        services.AddScoped<IMessageTokenProvider, MessageTokenProvider>();
        services.AddScoped<ITokenizer, Tokenizer>();
        services.AddScoped<ISmtpBuilder, SmtpBuilder>();
        services.AddScoped<IEmailSender, EmailSender>();
        services.AddScoped<ICheckoutAttributeFormatter, CheckoutAttributeFormatter>();
        services.AddScoped<IGiftCardService, GiftCardService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderReportService, OrderReportService>();
        services.AddScoped<IOrderProcessingService, OrderProcessingService>();
        services.AddScoped<IOrderTotalCalculationService, OrderTotalCalculationService>();
        services.AddScoped<IReturnRequestService, ReturnRequestService>();
        services.AddScoped<IRewardPointService, RewardPointService>();
        services.AddScoped<IShoppingCartService, ShoppingCartService>();
        services.AddScoped<ICustomNumberFormatter, CustomNumberFormatter>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IEncryptionService, EncryptionService>();
        services.AddScoped<IAuthenticationService, CookieAuthenticationService>();
        services.AddScoped<IUrlRecordService, UrlRecordService>();
        services.AddScoped<IShipmentService, ShipmentService>();
        services.AddScoped<IShippingService, ShippingService>();
        services.AddScoped<IDateRangeService, DateRangeService>();
        services.AddScoped<ITaxCategoryService, TaxCategoryService>();
        services.AddScoped<ICheckVatService, CheckVatService>();
        services.AddScoped<ITaxService, TaxService>();
        services.AddScoped<ILogger, DefaultLogger>();
        services.AddScoped<ICustomerActivityService, CustomerActivityService>();
        services.AddScoped<IForumService, ForumService>();
        services.AddScoped<IGdprService, GdprService>();
        services.AddScoped<IPollService, PollService>();
        services.AddScoped<IBlogService, BlogService>();
        services.AddScoped<ITopicService, TopicService>();
        services.AddScoped<INewsService, NewsService>();
        services.AddScoped<IDateTimeHelper, DateTimeHelper>();
        services.AddScoped<IDoJoinHtmlHelper, DoJoinHtmlHelper>();
        services.AddScoped<IScheduleTaskService, ScheduleTaskService>();
        services.AddScoped<IExportManager, ExportManager>();
        services.AddScoped<IImportManager, ImportManager>();
        services.AddScoped<IPdfService, PdfService>();
        services.AddScoped<IUploadService, UploadService>();
        services.AddScoped<IThemeProvider, ThemeProvider>();
        services.AddScoped<IThemeContext, ThemeContext>();
        services.AddScoped<IExternalAuthenticationService, ExternalAuthenticationService>();
        services.AddSingleton<IRoutePublisher, RoutePublisher>();
        services.AddScoped<IReviewTypeService, ReviewTypeService>();
        services.AddSingleton<IEventPublisher, EventPublisher>();
        services.AddScoped<ISettingService, SettingService>();
        services.AddScoped<IBBCodeHelper, BBCodeHelper>();
        services.AddScoped<IHtmlFormatter, HtmlFormatter>();
        services.AddScoped<IVideoService, VideoService>();
        services.AddScoped<IDoJoinUrlHelper, DoJoinUrlHelper>();
        services.AddScoped<IWidgetModelFactory, WidgetModelFactory>();

        //attribute services
        services.AddScoped(typeof(IAttributeService<,>), typeof(AttributeService<,>));

        //attribute parsers
        services.AddScoped(typeof(IAttributeParser<,>), typeof(Services.Attributes.AttributeParser<,>));

        //attribute formatter
        services.AddScoped(typeof(IAttributeFormatter<,>), typeof(AttributeFormatter<,>));

        //plugin managers
        services.AddScoped(typeof(IPluginManager<>), typeof(PluginManager<>));
        services.AddScoped<IAuthenticationPluginManager, AuthenticationPluginManager>();
        services.AddScoped<IMultiFactorAuthenticationPluginManager, MultiFactorAuthenticationPluginManager>();
        services.AddScoped<IWidgetPluginManager, WidgetPluginManager>();
        services.AddScoped<IExchangeRatePluginManager, ExchangeRatePluginManager>();
        services.AddScoped<IDiscountPluginManager, DiscountPluginManager>();
        services.AddScoped<IPaymentPluginManager, PaymentPluginManager>();
        services.AddScoped<IPickupPluginManager, PickupPluginManager>();
        services.AddScoped<IShippingPluginManager, ShippingPluginManager>();
        services.AddScoped<ITaxPluginManager, TaxPluginManager>();
        services.AddScoped<ISearchPluginManager, SearchPluginManager>();

        services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

        //register all settings
        var typeFinder = Singleton<ITypeFinder>.Instance;

        var settings = typeFinder.FindClassesOfType(typeof(ISettings), false).ToList();
        foreach (var setting in settings)
        {
            services.AddScoped(setting, serviceProvider =>
            {
                var storeId = DataSettingsManager.IsDatabaseInstalled()
                    ? serviceProvider.GetRequiredService<IStoreContext>().GetCurrentStore()?.Id ?? 0
                    : 0;

                return serviceProvider.GetRequiredService<ISettingService>().LoadSettingAsync(setting, storeId).Result;
            });
        }

        //picture service
        if (appSettings.Get<AzureBlobConfig>().Enabled)
            services.AddScoped<IPictureService, AzurePictureService>();
        else
            services.AddScoped<IPictureService, PictureService>();

        //roxy file manager
        services.AddScoped<IRoxyFilemanService, RoxyFilemanService>();
        services.AddScoped<IRoxyFilemanFileProvider, RoxyFilemanFileProvider>();

        //installation service
        services.AddScoped<IInstallationService, InstallationService>();

        //slug route transformer
        if (DataSettingsManager.IsDatabaseInstalled())
            services.AddScoped<SlugRouteTransformer>();

        //schedule tasks
        services.AddSingleton<ITaskScheduler, TaskScheduler>();
        services.AddTransient<IScheduleTaskRunner, ScheduleTaskRunner>();

        //event consumers
        var consumers = typeFinder.FindClassesOfType(typeof(IConsumer<>)).ToList();
        foreach (var consumer in consumers)
            foreach (var findInterface in consumer.FindInterfaces((type, criteria) =>
                     {
                         var isMatch = type.IsGenericType && ((Type)criteria).IsAssignableFrom(type.GetGenericTypeDefinition());
                         return isMatch;
                     }, typeof(IConsumer<>)))
                services.AddScoped(findInterface, consumer);

        //XML sitemap
        services.AddScoped<IXmlSiteMap, XmlSiteMap>();

        //register the Lazy resolver for .Net IoC
        var useAutofac = appSettings.Get<CommonConfig>().UseAutofac;
        if (!useAutofac)
            services.AddScoped(typeof(Lazy<>), typeof(LazyInstance<>));
    }

    /// <summary>
    /// Configure the using of added middleware
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    public void Configure(IApplicationBuilder application)
    {
    }

    /// <summary>
    /// Gets order of this startup configuration implementation
    /// </summary>
    public int Order => 2000;
}