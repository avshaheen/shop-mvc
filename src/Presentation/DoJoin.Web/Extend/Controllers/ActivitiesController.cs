using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Core.Domain.Customers;
using DoJoin.Core.Domain.Logging;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core;
using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Extend.Models.Core.Bookmark;
using DoJoin.Services.Extend.Models.Core.Reviews;
using DoJoin.Services.Localization;
using DoJoin.Web.Controllers;
using DoJoin.Web.Extend.Components;
using DoJoin.Web.Extend.Factories;
using DoJoin.Web.Extend.Infrastructure;
using DoJoin.Web.Extend.Infrastructure.Mapper;
using DoJoin.Web.Extend.Models;
using DoJoin.Web.Extend.Models.Activities;
using DoJoin.Web.Extend.Models.Bookmark;
using DoJoin.Web.Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Schema.NET;
using System;
using System.Linq.Dynamic.Core;
using System.Net;
using System.Text.Json;
using ILogger = DoJoin.Services.Logging.ILogger;




namespace DoJoin.Web.Extend.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class ActivitiesController : BaseApiController
    {
        #region Fields

        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected readonly AppSettings _appSettings;
        protected readonly ILocalizationService _localizationService;
        protected readonly IActivitiesModelFactory _activitiesModelFactory;
        protected readonly IStoreContext _storeContext;
        protected readonly IWorkContext _workContext;
        protected readonly IGenericAttributeService _genericAttributeService;
        protected readonly ICustomerService _customerService;

        #endregion

        #region Ctor

        public ActivitiesController(
            IApiHelper apiHelper,
            ILogger logger,
            AppSettings appSettings,
             ILocalizationService localizationService,
             IActivitiesModelFactory activitiesModelFactory,
             IStoreContext storeContext,
             IWorkContext workContext,
             IGenericAttributeService genericAttributeService,
             ICustomerService customerService
            )
        {
            _apiHelper = apiHelper;
            _logger = logger;
            _appSettings = appSettings;
            _localizationService = localizationService;
            _activitiesModelFactory = activitiesModelFactory;
            _storeContext = storeContext;
            _workContext = workContext;
            _genericAttributeService = genericAttributeService;
            _customerService = customerService;
        }

        #endregion

        #region Utilities
        protected virtual async Task<string> PrepareBookmarkCommandAsync(BookmarkCommand command)
        {
            try
            {
                var queryString = System.Web.HttpUtility.ParseQueryString(string.Empty);

                queryString.Add("Page", command.PageIndex > 0 ? command.PageIndex.ToString() : null);
                queryString.Add("PageSize", command.PageSize > 0 ? command.PageSize.ToString() : null);


                return queryString.ToString();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Exception on PrepareExploreActivitiesCommand command: {JsonSerializer.Serialize(command)}", ex);
                return "";
            }
        } 
        
        protected virtual async Task<ActivityAndComboResultModel> PrepareActivityAndComboResultModelAsync(
            ActivityAndComboResultModel activityAndComboResultModel,
            bool hasSchedulePromotion = false,
            string source = null,
            string refName = null)
        {
            try
            {

                activityAndComboResultModel.Activities = await _activitiesModelFactory.PrepareActivitySummeryModelAsync(activityAndComboResultModel.Activities, hasSchedulePromotion, source, refName);
                activityAndComboResultModel.Combos = await _activitiesModelFactory.PrepareComboSummeryModelAsync(activityAndComboResultModel.Combos, hasSchedulePromotion);

                return activityAndComboResultModel;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Exception on PrepareActivityAndComboResultModel command: {JsonSerializer.Serialize(activityAndComboResultModel)}", ex);
                return activityAndComboResultModel;
            }
        }
        protected virtual async Task<ExploreModel> PrepareExploreBreadcrumbAsync(ExploreModel model)
        {
            //prepare schema Breadcrumb
            var schemaBreadcrumb = new BreadcrumbList();

            var listItemsNew = new List<Schema.NET.IListItem>();
            listItemsNew.Add(new Schema.NET.ListItem()
            {

                Position = 0,
                Name = await _localizationService.GetResourceAsync("MobileMenu.Link.Home"),
                Item = new Thing()
                {
                    Id = new Uri(await _apiHelper.GetHomePageUrlAsync())
                }
            });

            listItemsNew.Add(new Schema.NET.ListItem()
            {

                Position = 1,
                Name = model.Result.SeoSection.Title,
                Item = new Thing()
                {
                    Id = new Uri(model.Result.SeoSection.Url)
                }
            });


            model.BreadcrumbSchema = schemaBreadcrumb;
            model.BreadcrumbSchema.ItemListElement = listItemsNew;

            return model;
        }
        protected virtual async Task<string> PrepareExploreActivitiesCommandAsync(ActivityReviewsCommand command)
        {
            try
            {
                var queryString = System.Web.HttpUtility.ParseQueryString(string.Empty);

                queryString.Add("Rate", command.Rate.ToString());
                queryString.Add("Page", command.PageIndex > 0 ? command.PageIndex.ToString() : null);
                queryString.Add("PageSize", command.PageSize > 0 ? command.PageSize.ToString() : null);


                return queryString.ToString();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Exception on PrepareExploreActivitiesCommand command: {JsonSerializer.Serialize(command)}", ex);
                return "";
            }
        }

        protected virtual async Task<string> PrepareExploreActivitiesCommandAsync(ActivityExtraDiscountsCommand command)
        {
            try
            {
                var queryString = System.Web.HttpUtility.ParseQueryString(string.Empty);

                queryString.Add("Page", command.PageIndex > 0 ? command.PageIndex.ToString() : null);
                queryString.Add("PageSize", command.PageSize > 0 ? command.PageSize.ToString() : null);


                return queryString.ToString();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Exception on PrepareExploreActivitiesCommand command: {JsonSerializer.Serialize(command)}", ex);
                return "";
            }
        }
        protected virtual async Task<string> PrepareExploreActivitiesCommandAsync(ExploreActivitiesCommand command)
        {
            try
            {
                (string dateFrom, string dateTo) = CommonHelpers.ToDoubleValues(command.Date);
                (string timeFrom, string timeTo) = CommonHelpers.ToDoubleValues(command.Time);
                (string priceFrom, string priceTo) = CommonHelpers.ToDoubleValues(command.Price);
                (string durationInMinuteFrom, string durationInMinuteTo) = CommonHelpers.ToDoubleValues(command.Duration);


                var queryString = System.Web.HttpUtility.ParseQueryString(string.Empty);

                queryString.Add("searchTerm", command.SearchTerm);
                queryString.Add("skipLog", command.SkipLog.ToString());
                queryString.Add("b2b", command.B2B.ToString());
                queryString.Add("categoryId", command.CategoryId > 0 ? command.CategoryId.ToString() : null);


                if (command.CategoryIds != null)
                    foreach (var id in command.CategoryIds)
                        queryString.Add("categoryIds", id.ToString());

                queryString.Add("collectionId", command.CollectionId > 0 ? command.CollectionId.ToString() : null);
                queryString.Add("city", command.City);
                queryString.Add("dateFrom", dateFrom);
                queryString.Add("dateTo", dateTo);
                queryString.Add("timeFrom", timeFrom);
                queryString.Add("timeTo", timeTo);
                queryString.Add("durationInMinuteFrom", durationInMinuteFrom);
                queryString.Add("durationInMinuteTo", durationInMinuteTo);
                queryString.Add("priceFrom", priceFrom);
                queryString.Add("priceTo", priceTo);
                queryString.Add("source", "");
                queryString.Add("promotion", command.Promotion.ToString());

                queryString.Add("Page", command.PageIndex > 0 ? command.PageIndex.ToString() : "1");
                queryString.Add("PageSize", command.PageSize > 0 ? command.PageSize.ToString() : "12");


                return queryString.ToString();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Exception on PrepareExploreActivitiesCommand command: {JsonSerializer.Serialize(command)}", ex);
                return "";
            }
        }
        protected virtual async Task<BaseResponseModel<HomeCategoryAM>> GetCategoryByIdAsync(int categoryId)
        {
            var response = await _apiHelper.RestSharpAsync<List<HomeCategoryAM>>
                (_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/Categories", HttpMethod.Get);

            if (!response.Success)
                return null;

            var category = response.Result.Where(c => c.Id == categoryId);

            if (category.Any())
            {
                return new BaseResponseModel<HomeCategoryAM>()
                {
                    RedirectUrl = response.RedirectUrl,
                    Result = response.Result.FirstOrDefault(c => c.Id == categoryId),
                    Message = response.Message,
                    Status = response.Status,
                    Success = response.Success,
                };
            }
            else
                return null;
        }
        protected virtual async Task<BaseResponseModel<HomeCollectionAM>> GetCollectionByIdAsync(int collectionId)
        {

            var response = await _apiHelper.RestSharpAsync<List<HomeCollectionAM>>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/Collections?includePrivate=true", HttpMethod.Get);

            if (!response.Success)
                return null;

            var ollection = response.Result.Where(c => c.Id == collectionId);

            if (ollection.Any())
            {

                return new BaseResponseModel<HomeCollectionAM>()
                {
                    RedirectUrl = response.RedirectUrl,
                    Result = response.Result.FirstOrDefault(c => c.Id == collectionId),
                    Message = response.Message,
                    Status = response.Status,
                    Success = response.Success,
                };
            }
            else
                return null;
        }

        #endregion

        #region Activities

        [HttpPost]
        public async Task<IActionResult> ApplyCheckoutDiscount(string discountCode, string redirectUrl)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            await _genericAttributeService.SaveAttributeAsync<string>(currentCustomer, DoJoinCustomerDefaults.DiscountCode, discountCode);

            return Json(new BaseResponseModel<object>()
            {
                RedirectUrl = redirectUrl ?? Url.RouteUrl("HomePage"),
                Success = true
            });
        }
        [HttpGet]
        public async Task<IActionResult> Activities(ExploreActivitiesCommand command, bool jsonResult = false)
        {
            var urlQuery = await PrepareExploreActivitiesCommandAsync(command);

            var response = await _apiHelper.RestSharpAsync<List<ActivitySummeryAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
               $"/Activities?{urlQuery}", HttpMethod.Get);

            var model = await _activitiesModelFactory.PrepareActivitySummeryModelFactoryAsync(response, new ActivitySummeryModel());

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ActivitiesDetails(int activityId = 0, bool jsonResult = false)
        {
            if (activityId == 0)
                return jsonResult ? Json(InvokeHttp404Json<object>()) : InvokeHttp404();

            var currentCustomer = await _workContext.GetCurrentCustomerAsync();


            var activitySeoSection = await _apiHelper.GetActivitySeoSectionAsync(activityId);
            var activityUrl = activitySeoSection.Url;

            if (string.IsNullOrEmpty(activityUrl))
                return jsonResult ? Json(InvokeHttp404Json<object>()) : InvokeHttp404();


            var incomingUrl = new Uri(new Uri((await _storeContext.GetCurrentStoreAsync()).Url), Request.Path).AbsoluteUri;

            if (!activityUrl.Equals(incomingUrl, StringComparison.OrdinalIgnoreCase))
                return jsonResult ? Json(await RedirectToUrlAsync(activityUrl, redirectStatusCode: StatusCodes.Status301MovedPermanently) ): await RedirectToUrlAsync(activityUrl, redirectStatusCode: StatusCodes.Status301MovedPermanently);

            var srcRef = await _apiHelper.GetLatestSrcRefAsync();

            var response = await _apiHelper.RestSharpAsync<ActivityAM>
                  (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/{activityId}?s={srcRef.Item1}&r={srcRef.Item2}", HttpMethod.Get);

            if (response.Status == (int)HttpStatusCode.NotFound)
                return jsonResult ? Json(InvokeHttp404Json<object>()) : InvokeHttp404();


            var model = await _activitiesModelFactory.PrepareActivitiesDetailsModelFactoryAsync(response, new ActivityModel());

            return jsonResult ? Json(model) : View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ActivityReviews(int activityId, ActivityReviewsCommand command)
        {
            if (activityId==0)
                return Json(InvokeHttp404Json<object>());

            var urlQuery = await PrepareExploreActivitiesCommandAsync(command);

            var response = await _apiHelper.RestSharpAsync<List<ReviewAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
          $"/Activities/{activityId}/Reviews?{urlQuery}", HttpMethod.Get);

            var model = await _activitiesModelFactory.PrepareActivityReviewsModelFactoryAsync(response, new ActivityReviewModel());
            return Json(model, new Newtonsoft.Json.JsonSerializerSettings { ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore });
        }

        [HttpGet]
        public async Task<IActionResult> ActivityExtraDiscounts(int? activityId, ActivityExtraDiscountsCommand command, bool jsonResult = false)
        {

            var urlQuery = await PrepareExploreActivitiesCommandAsync(command);

            var response = await _apiHelper.RestSharpAsync<List<ActivityExtraDiscountAM>>
                         (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/ExtraDiscounts?{urlQuery}", HttpMethod.Get);

            var model = await _activitiesModelFactory.PrepareExtraDiscountsModelFactoryAsync(response, new ActivityExtraDiscountModel());

            if (activityId != null)
                model.Result.FirstOrDefault(x => x.ActivityId == activityId.Value);

            return (jsonResult) ? Json(model) : View(model);

        }

        [HttpGet]
        public async Task<IActionResult> ActivityCombo(int comboId)
        {
            if (comboId == 0)
                return  InvokeHttp404();

            var comboSeoSection = await _apiHelper.GetComboSeoSectionAsync(comboId);
            var comboUrl = comboSeoSection.Url;

            if (string.IsNullOrEmpty(comboUrl))
                return InvokeHttp404();

            var incomingUrl = new Uri(new Uri((await _storeContext.GetCurrentStoreAsync()).Url), Request.Path).AbsoluteUri;

            if (!comboUrl.Equals(incomingUrl, StringComparison.OrdinalIgnoreCase))
                return await RedirectToUrlAsync(comboUrl, redirectStatusCode: StatusCodes.Status301MovedPermanently);

            var response = await _apiHelper.RestSharpAsync<ComboAM>
                (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/Combo/{comboId}", HttpMethod.Get);


            if (response.Status == (int)HttpStatusCode.NotFound)
                return  InvokeHttp404();

            var model = await _activitiesModelFactory.PrepareCombosModelFactoryAsync(response, new ComboModel());

            return View(model);

        }
        [HttpGet]
        public async Task<IActionResult> ExtraDiscountBadge()
        {
            var response = await _apiHelper.RestSharpAsync<ExtraDiscountBadgeAM>
                (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/ExtraDiscountBadge", HttpMethod.Get);

            return Json(response);

        }
        #endregion


        [HttpGet]
        public async Task<IActionResult> Category(int categoryId, ExploreActivitiesCommand command, bool jsonResult = false)
        {

            var categorySeoSection = await _apiHelper.GetCategorySeoSectionAsync(categoryId);
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();

            var categoryUrl = categorySeoSection.Url;

            if (string.IsNullOrEmpty(categoryUrl))
                return jsonResult ? Json(InvokeHttp404Json<object>()) : InvokeHttp404();

            var incomingUrl = $"{Request.Scheme}://{Request.Host}{Request.Path}";
            if (!categoryUrl.Equals(incomingUrl, StringComparison.OrdinalIgnoreCase))
                return jsonResult ? Json(await RedirectToUrlAsync(categoryUrl, redirectStatusCode: StatusCodes.Status301MovedPermanently)) : await RedirectToUrlAsync(categoryUrl, redirectStatusCode: StatusCodes.Status301MovedPermanently);




            var category = await GetCategoryByIdAsync(categoryId);

            if (category == null)
                return (jsonResult) ? Json(InvokeHttp404Json<object>()) : InvokeHttp404();


            var model = new ExploreModel();
            model.Result = new ActivityAndComboResultModel();
            model.CategoryId = categoryId;



            var srcRef = await _apiHelper.GetLatestSrcRefAsync();

            //get activities
            var urlQuery = await PrepareExploreActivitiesCommandAsync(command);
            var response = await _apiHelper.RestSharpAsync<ActivityAndComboAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
               $"/Activities/Combos?{urlQuery}&categoryIds={categoryId}&s={srcRef.Item1}&r={srcRef.Item2}", HttpMethod.Get,IsCached: false);


            if (response.Status == (int)HttpStatusCode.NotFound)
                return (jsonResult) ? Json(InvokeHttp404Json<object>()) : InvokeHttp404();


            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");
                return (jsonResult) ? Json(model) : View(nameof(Explore), model);

            }

            model.Result = response.Result.ToModel<ActivityAndComboResultModel>();
            model.Result = await PrepareActivityAndComboResultModelAsync(model.Result, command.Promotion, Convert.ToString((int)LogSource.Activity_Category), categoryId.ToString());

            model.Result.SeoSection = categorySeoSection.ToModel<SeoSectionModel>();
            model.Success = true;
            model.PageType = nameof(Category);

            await PrepareExploreBreadcrumbAsync(model);

            return (jsonResult) ? Json(model) : View(nameof(Explore), model);

        }

        [HttpGet]
        public async Task<IActionResult> Collection(int collectionId, ExploreActivitiesCommand command, bool jsonResult = false)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();


            var collectionSeoSection = await _apiHelper.GetCollectionSeoSectionAsync(collectionId);
            var collectionUrl = collectionSeoSection.Url;

            if (string.IsNullOrEmpty(collectionUrl))
                return jsonResult ? Json(InvokeHttp404Json<object>()) : InvokeHttp404();


            var incomingUrl = new Uri(new Uri((await _storeContext.GetCurrentStoreAsync()).Url), Request.Path).AbsoluteUri;
            if (!collectionUrl.Equals(incomingUrl, StringComparison.OrdinalIgnoreCase))
                return jsonResult ? Json(await RedirectToUrlAsync(collectionUrl, redirectStatusCode: StatusCodes.Status301MovedPermanently)) : await RedirectToUrlAsync(collectionUrl, redirectStatusCode: StatusCodes.Status301MovedPermanently);




            var collection = await GetCollectionByIdAsync(collectionId);

            if (collection == null)
                return (jsonResult) ? Json(InvokeHttp404Json<object>()) : InvokeHttp404();

            var model = new ExploreModel();
            model.Result = new ActivityAndComboResultModel();
            model.CollectionId = collection.Result.Id;

            var srcRef = await _apiHelper.GetLatestSrcRefAsync();

            //get activities
            var urlQuery = await PrepareExploreActivitiesCommandAsync(command);
            var response = await _apiHelper.RestSharpAsync<ActivityAndComboAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
               $"/Activities/Combos?{urlQuery}&collectionid={collectionId}&s={srcRef.Item1}&r={srcRef.Item2}", HttpMethod.Get, IsCached: false);

            if (response.Status == (int)HttpStatusCode.NotFound)
                return (jsonResult) ? Json(InvokeHttp404Json<object>()) : InvokeHttp404();


            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");
                return (jsonResult) ? Json(model) : View(nameof(Explore), model);

            }

            model.Result = response.Result.ToModel<ActivityAndComboResultModel>();
            model.Result = await PrepareActivityAndComboResultModelAsync(model.Result, command.Promotion,source: Convert.ToString((int)LogSource.Activity_Collection),collectionId.ToString());

            model.Result.SeoSection = collectionSeoSection.ToModel<SeoSectionModel>();
            model.PageType = nameof(Collection);
            model.Success = true;
            await PrepareExploreBreadcrumbAsync(model);

            return (jsonResult) ? Json(model) : View(nameof(Explore), model);
        }

        [HttpGet]
        public async Task<IActionResult> Explore(ExploreActivitiesCommand command, bool jsonResult = false)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();

            //set skiplog
            command.SkipLog = !((jsonResult == false && !string.IsNullOrEmpty(command.SearchTerm)) || (!string.IsNullOrEmpty(command.SearchTerm) && command.SearchTerm.Any(x => Char.IsWhiteSpace(x))));

            var srcRef = await _apiHelper.GetLatestSrcRefAsync();

            var urlQuery = await PrepareExploreActivitiesCommandAsync(command);
            var response = await _apiHelper.RestSharpAsync<ActivityAndComboAM>(_appSettings.Get<ApiConfig>().BaseUriCore,
               $"/Activities/Combos?{urlQuery}&s={srcRef.Item1}&r={srcRef.Item2}", HttpMethod.Get, IsCached: false);


            var model = new ExploreModel();
            model.Result = new ActivityAndComboResultModel();

            if (response.Status == (int)HttpStatusCode.NotFound)
                return (jsonResult) ? Json(InvokeHttp404Json<object>()) : InvokeHttp404();

            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");
                return (jsonResult) ? Json(model) : View(nameof(Explore), model);

            }

            model.Result = response.Result.ToModel<ActivityAndComboResultModel>();

            if (!string.IsNullOrEmpty(command.SearchTerm))
                model.Result = await PrepareActivityAndComboResultModelAsync(model.Result, command.Promotion, source: srcRef.Item1, refName: command.SearchTerm);
            else
                model.Result = await PrepareActivityAndComboResultModelAsync(model.Result, command.Promotion);

            model.PageType = nameof(Explore);
            model.Result.SeoSection = new SeoSectionModel()
            {
                Title = await _localizationService.GetResourceAsync("Explore.Title"),
                Description = await _localizationService.GetResourceAsync("Explore.Description"),
                Url = await _apiHelper.GetExploreUrlAsync()

            };
            await PrepareExploreBreadcrumbAsync(model);

            model.Success = true;
            return (jsonResult) ? Json(model) : View(model);

        }

        [HttpGet]
        public async Task<IActionResult> Deals(ExtraDiscountCommand command, bool jsonResult = false)
        {
            var model = new DealsModel();

            //get activities
            var urlQuery = await _activitiesModelFactory.PrepareExtraDiscountCommandAsync(command);
            var response = await _apiHelper.RestSharpAsync<List<ActivityExtraDiscountAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
               $"/Activities/ExtraDiscounts?{urlQuery}", HttpMethod.Get);

            model.Success = response.Success;
            model.Result = response.Result;
            model.Message = response.Message;


            return (jsonResult) ? Json(model) : View(model);
        }
        #region wishlist
        [HttpGet]
        public async Task<IActionResult> Wishlist(BookmarkCommand command)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var urlQuery = await PrepareBookmarkCommandAsync(command);
            var response = await _apiHelper.RestSharpAsync<List<BookmarkAM>>(_appSettings.Get<ApiConfig>().BaseUriCore,
             $"/Bookmark?{urlQuery}", HttpMethod.Get);
            var model = new BookmarkModel()
            {
                Result = response.Result,
                Message = response.Message,
                Success = response.Success
            };
              return View(model);

        }
        [HttpPost]
        public async Task<IActionResult> Wishlist(RequestBookmarkBodyModel body)
        {
            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(currentCustomer))
                return await RedirectToRouteAsync("HomePage", true);

            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriCore,
                "/Bookmark", HttpMethod.Post, body);

            var model = new BaseResponseModel<object>()
            {
                Message = response.Message,
                Result = response.Result,
                Status = response.Status,
                Success = response.Success,
                RedirectUrl = response.RedirectUrl,
            };

            return Json(model);
        }

        [HttpDelete]
        public async Task<IActionResult> Wishlist(int ActivityId)
        {
            var response = await _apiHelper.RestSharpAsync<object>(_appSettings.Get<ApiConfig>().BaseUriCore,
               $"/Bookmark/{ActivityId}", HttpMethod.Delete);

            var model = new BaseResponseModel<object>()
            {
                Message = response.Message,
                Result = response.Result,
                Status = response.Status,
                Success = response.Success,
                RedirectUrl = response.RedirectUrl,
            };
            return Json(model);
        }
        #endregion

        #region Schedule Packages

        [HttpGet]
        public async Task<IActionResult> SchedulePackages(int schedulesId, int? comboId)
        {

            var response = await _apiHelper.RestSharpAsync<List<PackageAM>>
            (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/Schedules/{schedulesId}/Packages?comboId={comboId}", HttpMethod.Get);

            var model = await _activitiesModelFactory.PreparePackagesModelFactoryAsync(response, new PackageModel());

            return Json(await RenderPartialViewToStringAsync("_ActivityTicketSchedulePackages", model));
        }

        #endregion

        #region Package Schedules

        [HttpGet]
        [CheckLanguageSeoCode(ignore: true)]
        public async Task<IActionResult> ActivitySchedules(int activitiesId, int? comboId, string timeZone)
        {
            return Json(await RenderViewComponentToStringAsync(typeof(ScheduleViewComponent), new { ActivitiesId = activitiesId, comboId, timeZone }));
        }


        [HttpGet]
        public async Task<IActionResult> PackageSchedules(int packageId, int? comboId)
        {
            return Json(await RenderViewComponentToStringAsync(typeof(GetSchedulesByPackageIdViewComponent), new { PackageId = packageId, ComboId = comboId }));
        }

        #endregion

        #region Activity Packages

        [HttpGet]
        public async Task<IActionResult> ActivityPackages(int id)
        {
            var response = await _apiHelper.RestSharpAsync<List<PackageAM>>(
                _appSettings.Get<ApiConfig>().BaseUriCore,
                $"/Activities/{id}/Packages",
                HttpMethod.Get
            );

            var model = await _activitiesModelFactory.PreparePackagesModelFactoryAsync(response, new PackageModel());

            return Json(await RenderPartialViewToStringAsync("_ActivityPackagesFirst", model));
        }

        #endregion


        #region Combo

        [HttpGet]
        public async Task<IActionResult> GetActivitiesDetailsForCombo(int activityId = 0, int comboId = 0)
        {
            if (activityId == 0)
                return Json(InvokeHttp404());

            var response = await _apiHelper.RestSharpAsync<ActivityAM>
                  (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/{activityId}?s={(int)LogSource.Activity_Combo}&r={comboId}", HttpMethod.Get);

            if (response.Status == (int)HttpStatusCode.NotFound)
                return Json(InvokeHttp404());

            var model = await _activitiesModelFactory.PrepareActivitiesDetailsModelFactoryAsync(response, new ActivityModel());

            return Json(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetActivityDetailsAndOverviewForCombo(int activityId = 0)
        {
            if (activityId == 0)
                return InvokeHttp404();

            var response = await _apiHelper.RestSharpAsync<ActivityAM>
                  (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/{activityId}", HttpMethod.Get);

            if (response.Status == (int)HttpStatusCode.NotFound)
                return InvokeHttp404();


            var model = await _activitiesModelFactory.PrepareActivitiesDetailsModelFactoryAsync(response, new ActivityModel());

            return Json(await RenderPartialViewToStringAsync("_ActivityDescriptionAndOverview", model));
        }

        [HttpGet]
        public async Task<IActionResult> GetActivityDetailsReviewsForCombo(int activityId = 0)
        {
            if (activityId == 0)
                return InvokeHttp404();

            var response = await _apiHelper.RestSharpAsync<ActivityAM>
                  (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/{activityId}", HttpMethod.Get);

            if (response.Status == (int)HttpStatusCode.NotFound)
                return InvokeHttp404();

            var model = await _activitiesModelFactory.PrepareActivitiesDetailsModelFactoryAsync(response, new ActivityModel());

            return Json(await RenderPartialViewToStringAsync("_ActivityReviews", model));
        }

        [HttpGet]
        public async Task<IActionResult> ComboPackages(int activityId = 0, int comboId = 0)
        {
            if (activityId == 0 || comboId == 0)
                return Json(InvokeHttp404());

            var response = await _apiHelper.RestSharpAsync<List<PackageAM>>(
                _appSettings.Get<ApiConfig>().BaseUriCore,
                $"/Activities/{activityId}/Packages?comboId={comboId}",
                HttpMethod.Get
            );

            var model = await _activitiesModelFactory.PreparePackagesModelFactoryAsync(response, new PackageModel());

            return Json(await RenderPartialViewToStringAsync("_ComboPackagesFirst", model));
        }

        [HttpGet]
        public async Task<IActionResult> ComboSchedulePackages(int activityId = 0, int comboId = 0)
        {
            if (activityId == 0 || comboId == 0)
                return Json(InvokeHttp404());

            return Json(await RenderPartialViewToStringAsync("_ComboScheduleFirst", new Tuple<int, int>(activityId, comboId)));
        }

        [HttpGet]
        public async Task<IActionResult> GetSchedulePackagesForCombo(int schedulesId, int? comboId)
        {
            if (schedulesId == 0 || comboId == 0)
                return Json(InvokeHttp404());

            var response = await _apiHelper.RestSharpAsync<List<PackageAM>>
            (_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/Schedules/{schedulesId}/Packages?comboId={comboId}", HttpMethod.Get);

            var model = await _activitiesModelFactory.PreparePackagesModelFactoryAsync(response, new PackageModel());

            return Json(model);
        }

        #endregion

    }
}
