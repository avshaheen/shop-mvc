using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Core.Domain;
using DoJoin.Core.Domain.Messages;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core;
using DoJoin.Services.Extend.Models.Core.Home;
using DoJoin.Services.Helpers;
using DoJoin.Services.Localization;
using DoJoin.Services.Messages;
using DoJoin.Web.Controllers;
using DoJoin.Web.Extend.Models;
using Microsoft.AspNetCore.Mvc;
using Schema.NET;
using ILogger = DoJoin.Services.Logging.ILogger;

namespace DoJoin.Web.Extend.Controllers
{
    public class HomeController : BaseApiController
    {
        #region Fields

        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected readonly IWorkContext _workContext;
        protected readonly AppSettings _appSettings;
        protected readonly IUserAgentHelper _userAgentHelper;
        protected readonly ILocalizationService _localizationService;
        protected readonly ICustomerService _customerService;
        protected readonly IStoreContext _storeContext;
        protected readonly StoreInformationSettings _storeInformationSettings;
        protected readonly IEmailAccountService _emailAccountService;
        protected readonly EmailAccountSettings _emailAccountSettings;

        #endregion

        #region Ctor

        public HomeController(IApiHelper apiHelper,
            ILogger logger,
            IWorkContext workContext,
            AppSettings appSettings,
            IUserAgentHelper userAgentHelper,
            ILocalizationService localizationService,
            ICustomerService customerService,
             IStoreContext storeContext,
             StoreInformationSettings storeInformationSettings,
             IEmailAccountService emailAccountService,
             EmailAccountSettings emailAccountSettings
            )
        {
            _apiHelper = apiHelper;
            _logger = logger;
            _workContext = workContext;
            _appSettings = appSettings;
            _userAgentHelper = userAgentHelper;
            _localizationService = localizationService;
            _customerService = customerService;
            _storeContext = storeContext;
            _storeInformationSettings = storeInformationSettings;
            _emailAccountService = emailAccountService;
            _emailAccountSettings = emailAccountSettings;

        }

        #endregion

        #region Utilities
        protected virtual async Task<List<HomeSectionAM>> PrepareHomeSectionsUrlAsync(List<HomeSectionAM> model)
        {
            foreach (var section in model)
            {
                if (section.Explore == true)
                    section.Url = await _apiHelper.GetExploreUrlAsync(new Dictionary<string, string> { { LogType.Source, $"{(int)LogSource.List_Explore}" }, { LogType.RefName, $"{section.Id}" } });

                else if (section.Link != null)
                    section.Url = section.Link.ToString();

                else if (section.CategoryId != null)
                {
                    if (section.HasSchedulePromotion)
                        section.Url = (await _apiHelper.GetCategorySeoSectionAsync(section.CategoryId.Value, new Dictionary<string, string> { { "promotion", "true" }, { LogType.Source, $"{(int)LogSource.List_Explore}" }, { LogType.RefName, $"{section.Id}" } })).Url;
                    else
                        section.Url = (await _apiHelper.GetCategorySeoSectionAsync(section.CategoryId.Value, new Dictionary<string, string> { { LogType.Source, $"{(int)LogSource.List_Explore}" }, { LogType.RefName, $"{section.Id}" } })).Url;
                }

                else if (section.ActivityId != null)
                {
                    if (section.HasSchedulePromotion)
                        section.Url = (await _apiHelper.GetActivitySeoSectionAsync(section.ActivityId.Value, new Dictionary<string, string> { { "promotion", "true" }, { LogType.Source, $"{(int)LogSource.Activity_Explore}" }, { LogType.RefName, $"{section.Id}" } })).Url;
                    else
                        section.Url = (await _apiHelper.GetActivitySeoSectionAsync(section.ActivityId.Value, new Dictionary<string, string> { { LogType.Source, $"{(int)LogSource.Activity_Explore}" }, { LogType.RefName, $"{section.Id}" } })).Url;
                }

                else if (section.ComboId != null)
                {
                    if (section.HasSchedulePromotion)
                        section.Url = (await _apiHelper.GetComboSeoSectionAsync(section.ComboId.Value, new Dictionary<string, string> { { "promotion", "true" } })).Url;
                    else
                        section.Url = (await _apiHelper.GetComboSeoSectionAsync(section.ComboId.Value)).Url;
                }
                else if (section.RouteFor != null)
                {
                    switch (section.RouteFor)
                    {
                        case HomeSectionRouteFor.Balance:
                            section.Url = await _apiHelper.RouteUrlAsync(routeName: "Balance");
                            break;
                        case HomeSectionRouteFor.Deals:
                            section.Url = await _apiHelper.RouteUrlAsync(routeName: "Deals");
                            break;
                        case HomeSectionRouteFor.Campaign:
                            section.Url = await _apiHelper.RouteUrlAsync(routeName: "CampainPage");
                            break;
                        case HomeSectionRouteFor.Trip:
                            section.Url = "/ourapp";
                            break;
                        case HomeSectionRouteFor.Explore:
                            section.Url = await _apiHelper.GetExploreUrlAsync(new Dictionary<string, string> { { LogType.Source, $"{(int)LogSource.List_Explore}" }, { LogType.RefName, $"{section.Id}" } });
                            break;
                    }
                }

                else if (section.CollectionId != null)
                {
                    if (section.HasSchedulePromotion)
                        section.Url = (await _apiHelper.GetCollectionSeoSectionAsync(section.CollectionId.Value, new Dictionary<string, string> { { "promotion", "true" }, { LogType.Source, $"{(int)LogSource.List_Explore}" }, { LogType.RefName, $"{section.Id}" } })).Url;
                    else
                        section.Url = (await _apiHelper.GetCollectionSeoSectionAsync(section.CollectionId.Value, new Dictionary<string, string> { { LogType.Source, $"{(int)LogSource.List_Explore}" }, { LogType.RefName, $"{section.Id}" } })).Url;

                }
                else
                    section.Url = await _apiHelper.GetHomePageUrlAsync();


                if (string.IsNullOrEmpty(section.ThumbnailsAlt))
                {
                    section.ThumbnailsAlt = await _localizationService.GetResourceAsync("Homepage.thumbnailsAlt");
                }


                foreach (var slider in section.Sliders)
                {
                    if (string.IsNullOrEmpty(slider.ThumbnailsAlt))
                        slider.ThumbnailsAlt = await _localizationService.GetResourceAsync("Homepage.thumbnailsAlt");

                    if (slider.Link != null)
                        slider.Url = slider.Link.ToString();

                    else if (slider.Explore == true)
                        slider.Url = await _apiHelper.GetExploreUrlAsync();

                    else if (slider.Link != null)
                        slider.Url = slider.Link.ToString();


                    else if (slider.CategoryId != null)
                    {
                        if (slider.HasSchedulePromotion)
                            slider.Url = (await _apiHelper.GetCategorySeoSectionAsync(slider.CategoryId.Value, new Dictionary<string, string> { { "promotion", "true" } })).Url;
                        else
                            slider.Url = (await _apiHelper.GetCategorySeoSectionAsync(slider.CategoryId.Value)).Url;
                    }


                    else if (slider.ActivityId != null)
                    {
                        if (slider.HasSchedulePromotion)
                            slider.Url = (await _apiHelper.GetActivitySeoSectionAsync(slider.ActivityId.Value, new Dictionary<string, string> { { "promotion", "true" }, { LogType.Source, $"{(int)LogSource.Activity_Explore}" }, { LogType.RefName, $"{section.Id}" } })).Url;
                        else
                            slider.Url = (await _apiHelper.GetActivitySeoSectionAsync(slider.ActivityId.Value, new Dictionary<string, string> { { LogType.Source, $"{(int)LogSource.Activity_Explore}" }, { LogType.RefName, $"{section.Id}" } })).Url;

                    }

                    else if (slider.ComboId != null)
                    {
                        if (slider.HasSchedulePromotion)
                            slider.Url = (await _apiHelper.GetComboSeoSectionAsync(slider.ComboId.Value, new Dictionary<string, string> { { "promotion", "true" } })).Url;
                        else
                            slider.Url = (await _apiHelper.GetComboSeoSectionAsync(slider.ComboId.Value)).Url;

                    }

                    else if (slider.CollectionId != null)
                    {
                        if (slider.HasSchedulePromotion)
                            slider.Url = (await _apiHelper.GetCollectionSeoSectionAsync(slider.CollectionId.Value, new Dictionary<string, string> { { "promotion", "true" } })).Url;
                        else
                            slider.Url = (await _apiHelper.GetCollectionSeoSectionAsync(slider.CollectionId.Value)).Url;

                    }
                    else if (slider.RouteFor != null)
                    {
                        switch (slider.RouteFor)
                        {
                            case HomeSectionRouteFor.Balance:
                                slider.Url = await _apiHelper.RouteUrlAsync(routeName: "Balance");
                                break;
                            case HomeSectionRouteFor.Deals:
                                slider.Url = await _apiHelper.RouteUrlAsync(routeName: "Deals");
                                break;
                            case HomeSectionRouteFor.Campaign:
                                slider.Url = await _apiHelper.RouteUrlAsync(routeName: "CampainPage");
                                break;
                            case HomeSectionRouteFor.Trip:
                                slider.Url = "/ourapp";
                                break;
                            case HomeSectionRouteFor.Explore:
                                slider.Url = await _apiHelper.GetExploreUrlAsync();
                                break;
                        }
                    }
                    else
                        slider.Url = await _apiHelper.GetHomePageUrlAsync();

                }

                foreach (var review in section.Reviews)
                {
                    if (string.IsNullOrEmpty(review.UserAvatar))
                    {
                        review.UserAvatar = await _localizationService.GetResourceAsync("Homepage.DefaultAvatar");
                    }

                    if (string.IsNullOrEmpty(review.ActivityThumbnailsAlt))
                        review.ActivityThumbnailsAlt = review.Text;

                    review.Url = (await _apiHelper.GetActivitySeoSectionAsync(review.ActivityId, new Dictionary<string, string> { { LogType.Source, $"{(int)LogSource.Activity_Explore}" }, { LogType.RefName, $"{section.Id}" } })).Url;
                }


                foreach (var activity in section.Activities)
                {
                    activity.ThumbnailsAlt = string.Format(await _localizationService.GetResourceAsync("Common.ImageAlt"), activity.Name);

                    if (section.HasSchedulePromotion)
                        activity.Url = (await _apiHelper.GetActivitySeoSectionAsync(activity.Id, new Dictionary<string, string> { { "promotion", "true" }, { LogType.Source, $"{(int)LogSource.Activity_Explore}" }, { LogType.RefName, $"{section.Id}" } })).Url;
                    else
                        activity.Url = (await _apiHelper.GetActivitySeoSectionAsync(activity.Id, new Dictionary<string, string> { { LogType.Source, $"{(int)LogSource.Activity_Explore}" }, { LogType.RefName, $"{section.Id}" } })).Url;
                }

                foreach (var category in section.Categories)
                {
                    category.ThumbnailsAlt = string.Format(await _localizationService.GetResourceAsync("Common.ImageAlt"), category.Name);

                    if (section.HasSchedulePromotion)
                        category.Url = (await _apiHelper.GetCategorySeoSectionAsync(category.Id, new Dictionary<string, string> { { "promotion", "true" } })).Url;
                    else
                        category.Url = (await _apiHelper.GetCategorySeoSectionAsync(category.Id)).Url;
                }

                foreach (var cllection in section.Collections)
                {
                    cllection.ThumbnailsAlt = string.Format(await _localizationService.GetResourceAsync("Common.ImageAlt"), cllection.Name);

                    if (section.HasSchedulePromotion)
                        cllection.Url = (await _apiHelper.GetCollectionSeoSectionAsync(cllection.Id, new Dictionary<string, string> { { "promotion", "true" } })).Url;
                    else
                        cllection.Url = (await _apiHelper.GetCollectionSeoSectionAsync(cllection.Id)).Url;

                }

                foreach (var combo in section.Combos)
                {
                    combo.ThumbnailsAlt = string.Format(await _localizationService.GetResourceAsync("Common.ImageAlt"), combo.Name);

                    if (section.HasSchedulePromotion)
                        combo.Url = (await _apiHelper.GetComboSeoSectionAsync(combo.Id, new Dictionary<string, string> { { "promotion", "true" } })).Url;
                    else
                        combo.Url = (await _apiHelper.GetComboSeoSectionAsync(combo.Id)).Url;
                }



            }



            return model;
        }
        #endregion

        #region Method

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new HomePageModel();
            //for mobile devices
            var forMobile = _userAgentHelper.IsMobileDevice() ? "?forMobile=true" : "";

            var response = await _apiHelper.RestSharpAsync<List<HomeSectionAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
                  $"/Home{forMobile}", HttpMethod.Get);

            var customer = await _workContext.GetCurrentCustomerAsync();

            model.Result = response.Result;

            if (response.Success)
            {

                var imageTest = await _localizationService.GetResourceAsync("Sample_Seo_Image");
                if (imageTest == "/")
                    imageTest = null;

                ///"/Themes/MainTheme/Content/images/test.webp";
                var homePageModel = await PrepareHomeSectionsUrlAsync(response.Result);

                //prepare test img
                if (imageTest != null)
                    foreach (var section in homePageModel)
                    {
                        foreach (var slider in section.Sliders)
                        {

                            if (!string.IsNullOrEmpty(imageTest))
                                if (!string.IsNullOrEmpty(slider.ImageUrl))
                                    slider.ImageUrl = imageTest;

                        }

                        foreach (var review in section.Reviews)
                        {

                            if (!string.IsNullOrEmpty(imageTest))
                                if (!string.IsNullOrEmpty(review.ActivityImageUrl))
                                    review.ActivityImageUrl = imageTest;

                            if (!string.IsNullOrEmpty(imageTest))
                                if (!string.IsNullOrEmpty(review.UserAvatar))
                                    review.UserAvatar = imageTest;
                        }

                        if (string.IsNullOrEmpty(section.ThumbnailsAlt))
                        {
                            if (!string.IsNullOrEmpty(imageTest))
                                if (!string.IsNullOrEmpty(section.ImageUrl))
                                    section.ImageUrl = imageTest;
                        }


                        foreach (var activity in section.Activities)
                        {
                            if (!string.IsNullOrEmpty(imageTest))
                                if (!string.IsNullOrEmpty(activity.SquareImageUrl))
                                    activity.SquareImageUrl = imageTest;
                        }

                        foreach (var category in section.Categories)
                        {

                            if (!string.IsNullOrEmpty(imageTest))
                                if (!string.IsNullOrEmpty(category.ImageUrl))
                                    category.ImageUrl = imageTest;

                        }
                        foreach (var Collection in section.Collections)
                        {
                            if (!string.IsNullOrEmpty(imageTest))
                                if (!string.IsNullOrEmpty(Collection.ImageUrl))
                                    Collection.ImageUrl = imageTest;

                        }

                        foreach (var combo in section.Combos)
                        {
                            if (!string.IsNullOrEmpty(imageTest))
                                if (!string.IsNullOrEmpty(combo.SquareImageUrl))
                                    combo.SquareImageUrl = imageTest;
                        }



                    }


                model.Success = true;

                var defaultStore = await _storeContext.GetCurrentStoreAsync();

                //ImageObject logo schema
                var imageObjectSchema = new ImageObject();
                imageObjectSchema.Url = new Uri($"{await _apiHelper.RouteUrlAsync()}icons_0/android-chrome-512x512.png");
                imageObjectSchema.ContentUrl = new Uri($"{await _apiHelper.RouteUrlAsync()}icons/icons_0/android-chrome-512x512.png");
                imageObjectSchema.Width = new QuantitativeValue()
                {
                    Value = 512,
                    UnitCode = "E37",
                    UnitText = "pixel"
                };

                imageObjectSchema.Height = new QuantitativeValue()
                {
                    Value = 512,
                    UnitCode = "E37",
                    UnitText = "pixel"
                };
                imageObjectSchema.Caption = $"{defaultStore.DefaultTitle} Logo";
                imageObjectSchema.Name = defaultStore.DefaultTitle;
                /////////////////////////////////////
                ///
                //HomePage org Schema
                var homePageOrgSchema = new Organization();
                homePageOrgSchema.Name = defaultStore.DefaultTitle;
                homePageOrgSchema.LegalName = defaultStore.CompanyName;
                homePageOrgSchema.Url = new Uri(await _apiHelper.GetHomePageUrlAsync());
                homePageOrgSchema.Description = defaultStore.DefaultMetaDescription;
                try
                {
                    var defaultEmail = await _emailAccountService.GetEmailAccountByIdAsync(_emailAccountSettings.DefaultEmailAccountId);
                    homePageOrgSchema.Email = defaultEmail.Email;

                    homePageOrgSchema.SameAs = new List<Uri>() {
                    new Uri(_storeInformationSettings.FacebookLink),
                    new Uri(_storeInformationSettings.InstagramLink),
                    new Uri(_storeInformationSettings.TwitterLink),
                    new Uri(_storeInformationSettings.YoutubeLink),
                    new Uri(_storeInformationSettings.LinkedInLink),
                };
                }
                catch (Exception ex)
                {
                    await _logger.ErrorAsync("Error initial homePage sachema ", ex);
                }
                homePageOrgSchema.Logo = imageObjectSchema;
                homePageOrgSchema.Address = new PostalAddress()
                {
                    StreetAddress = defaultStore.CompanyAddress,
                    AddressLocality = "Dubai",
                    AddressCountry = "AE"
                };


                //HomePage website Schema
                var homePageSchema = new WebSite();
                homePageSchema.Name = await _localizationService.GetLocalizedAsync(await _storeContext.GetCurrentStoreAsync(), s => s.HomepageTitle);
                homePageSchema.Description = await _localizationService.GetLocalizedAsync(await _storeContext.GetCurrentStoreAsync(), s => s.HomepageDescription);
                homePageSchema.Url = new Uri(await _apiHelper.GetHomePageUrlAsync());
                homePageSchema.InLanguage = (await _workContext.GetWorkingLanguageAsync()).LanguageCulture;
                homePageSchema.Publisher = homePageOrgSchema;

                homePageSchema.PotentialAction = new SearchAction()
                {
                    Target = new Uri(await _apiHelper.GetExploreUrlAsync() + "?q={search_term_string}"),
                    QueryInput = "required name=search_term_string",
                };


                //HomePage website Schema
                var homeWebPageSchema = new WebPage();
                homeWebPageSchema.Url = new Uri(await _apiHelper.GetHomePageUrlAsync());
                homeWebPageSchema.Name = "Home";
                homeWebPageSchema.Description = await _localizationService.GetLocalizedAsync(await _storeContext.GetCurrentStoreAsync(), s => s.HomepageDescription);
                homeWebPageSchema.IsPartOf = homePageSchema;
                homeWebPageSchema.InLanguage = (await _workContext.GetWorkingLanguageAsync()).LanguageCulture;
                homeWebPageSchema.Breadcrumb = new BreadcrumbList()
                {
                    ItemListElement = new ListItem()
                    {
                        Position = 1,
                        Name = "Home",
                    }
                };

                model.HomePageSchema = homeWebPageSchema;


                model.IsRegistered = await _customerService.IsRegisteredAsync(customer);
                return View(model);
            }
            else
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAppSettings()
        {
            var response = await _apiHelper.RestSharpAsync<AppSettingAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/AppSettings", HttpMethod.Get, IsCached: true);

            return Ok(response);
        }

        #endregion
    }

}