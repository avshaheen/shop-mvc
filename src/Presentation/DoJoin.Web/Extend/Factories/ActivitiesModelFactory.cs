using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Services.Catalog;
using DoJoin.Services.Customers;
using DoJoin.Services.Directory;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core;
using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Extend.Models.Core.Reviews;
using DoJoin.Services.Localization;
using DoJoin.Web.Extend.Infrastructure.Mapper;
using DoJoin.Web.Extend.Models.Activities;
using Markdig;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using System.Text.Json;
using Schema.NET;
using ILogger = DoJoin.Services.Logging.ILogger;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Wordprocessing;
using QuestPDF;
using DoJoin.Core.Domain.Customers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using DoJoin.Services.Common;
using System.Diagnostics;
using DoJoin.Web.Extend.Models;
using LinqToDB.Tools;
using NUglify.Helpers;
using Microsoft.Extensions.Azure;
using FluentMigrator.Expressions;


namespace DoJoin.Web.Extend.Factories
{
    public class ActivitiesModelFactory : IActivitiesModelFactory
    {
        protected readonly ILocalizationService _localizationService;
        protected readonly IUrlHelperFactory _urlHelperFactory;
        protected readonly IActionContextAccessor _actionContextAccessor;
        protected readonly IApiHelper _apiHelper;
        protected readonly ICurrencyService _currencyService;
        protected readonly IWorkContext _workContext;
        protected readonly IPriceFormatter _priceFormatter;
        protected readonly AppSettings _appSettings;
        protected readonly ICustomerService _customerService;
        protected readonly ILogger _logger;
        protected readonly IGenericAttributeService _genericAttributeService;
        protected readonly IHttpContextAccessor _httpContextAccessor;


        public ActivitiesModelFactory(
            ILocalizationService localizationService,
            IUrlHelperFactory urlHelperFactory,
            IActionContextAccessor actionContextAccessor,
            IApiHelper apiHelper,
            ICurrencyService currencyService,
            IWorkContext workContext,
            IPriceFormatter priceFormatter,
            AppSettings appSettings,
             ICustomerService customerService,
             ILogger logger,
             IGenericAttributeService genericAttributeService,
             IHttpContextAccessor httpContextAccessor

            )
        {
            _localizationService = localizationService;
            _urlHelperFactory = urlHelperFactory;
            _actionContextAccessor = actionContextAccessor;
            _apiHelper = apiHelper;
            _currencyService = currencyService;
            _workContext = workContext;
            _priceFormatter = priceFormatter;
            _appSettings = appSettings;
            _customerService = customerService;
            _logger = logger;
            _genericAttributeService = genericAttributeService;
            _httpContextAccessor = httpContextAccessor;
        }


        public async Task<ComboModel> PrepareCombosModelFactoryAsync(BaseResponseModel<ComboAM> response, ComboModel model)
        {

            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");
                return model;
            }
            else
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                model.Result = response.Result.ToModel<ComboResultModel>();

                if (model.Result.Price.HasValue)
                {
                    model.Result.PriceValue = await model.Result.Price.Value.RenderPriceAsync();
                }

                if (model.Result.FinalPrice != null && model.Result.FinalPrice.HasValue)
                {
                    model.Result.FinalPriceValue = await model.Result.FinalPrice.Value.RenderPriceAsync();

                    var settings = await _apiHelper.RestSharpAsync<AppSettingAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/AppSettings", HttpMethod.Get, IsCached: true);

                    if ((double)model.Result.FinalPrice.Value > 0)
                    {
                        if (settings.Result.IsTabbyEnabled)
                        {
                            model.Result.TabbyPrice = await ((double)model.Result.FinalPrice.Value).RenderPriceValueAsync();
                            model.Result.TabbyPriceStr = await ((double)model.Result.FinalPrice.Value / 4).RenderPriceAsync();
                        }


                        if (settings.Result.IsTamaraEnabled)
                        {
                            model.Result.TamaraPrice = await ((double)model.Result.FinalPrice.Value).RenderPriceValueAsync();
                            model.Result.TamaraPriceStr = await ((double)model.Result.FinalPrice.Value / 4).RenderPriceAsync();
                        }

                        model.Result.ShowTabby = settings.Result.IsTabbyEnabled && !(_httpContextAccessor.HttpContext?.Request?.Cookies["source"] == "0");
                        model.Result.ShowTamara = settings.Result.IsTamaraEnabled && !(_httpContextAccessor.HttpContext?.Request?.Cookies["source"] == "0");

                    }
                }

                var comboSeoSection = await _apiHelper.GetComboSeoSectionAsync(model.Result.Id);


                model.Result.SeoSection = comboSeoSection.ToModel<SeoSectionModel>();

                model.Result.IsLogined = await _customerService.IsRegisteredAsync(customer);
                model.Success = true;
            }

            return model;

        }
        public async Task<ExtraDiscountBadgeModel> PrepareExtraDiscountsBadgeModelFactoryAsync(BaseResponseModel<ExtraDiscountBadgeAM> response, ExtraDiscountBadgeModel model)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");
                return model;
            }
            else
            {
                model.Result = response.Result;
                model.Success = true;
            }
            return model;

        }
        public async Task<ActivityExtraDiscountModel> PrepareExtraDiscountsModelFactoryAsync(BaseResponseModel<List<ActivityExtraDiscountAM>> response, ActivityExtraDiscountModel model)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");
                return model;
            }
            else
            {
                foreach (var item in response.Result)
                {
                    if (item.Price.HasValue)
                        item.Price = await item.Price.Value.RenderPriceValueAsync();

                    if (item.FinalPrice.HasValue)
                        item.FinalPrice = await item.FinalPrice.Value.RenderPriceValueAsync();
                }
                model.Result = response.Result;
                model.SeoSection.Title = await _localizationService.GetResourceAsync("ExtraDiscount.Title");
                model.SeoSection.Description = await _localizationService.GetResourceAsync("ExtraDiscount.Description");
                model.Success = true;
            }
            return model;

        }
        public async Task<PackageModel> PreparePackagesModelFactoryAsync(BaseResponseModel<List<PackageAM>> response, PackageModel model)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");

                return model;
            }
            else
            {
                var settings = await _apiHelper.RestSharpAsync<AppSettingAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/AppSettings", HttpMethod.Get, IsCached: true);

                var deals = await _apiHelper.RestSharpAsync<List<ActivityExtraDiscountAM>>(_appSettings.Get<ApiConfig>().BaseUriCore, $"/Activities/ExtraDiscounts", HttpMethod.Get);

                var packageResultModel = new List<PackageResultModel>();
                var discountCode = await _genericAttributeService.GetAttributeAsync<string>(await _workContext.GetCurrentCustomerAsync(), DoJoinCustomerDefaults.DiscountCode);

                foreach (var package in response.Result)
                {
                    var packageResponseModel = package.ToModel<PackageResultModel>();
                    if (package.Units.Any() && settings.Success)
                    {
                        if (package.Units.FirstOrDefault().Price > 0)
                        {
                            packageResponseModel.Points = (int)package.Units.FirstOrDefault().FinalPrice * settings.Result.PointPerAedReward;
                            double totalCashbackVal = packageResponseModel.Points * settings.Result.PointToAedConversionRate;

                            if (totalCashbackVal > 0)
                                packageResponseModel.CashBack = await totalCashbackVal.RenderPriceAsync();
                        }
                    }

                    //prepare extra discount
                    if (deals.Success && deals.Result != null)
                        foreach (var deal in deals.Result.Where(deal => deal.Code == discountCode))
                        {
                            if (deal.PackageIds.Contains(package.Id))
                            {
                                packageResponseModel.HasExtraDiscount = true;
                                packageResponseModel.ExtraDiscountPercentage = deal.Percentage;
                                if (deal.Percentage.HasValue || deal.Amount.HasValue)
                                    packageResponseModel.ExtraDiscountMessage = string.Format(await _localizationService.GetResourceAsync("Package.ExtraDiscountMessage"), deal.Percentage.HasValue ? $"{deal.Percentage}%" : await deal.Amount.Value.RenderPriceAsync());

                                if (deal.Amount.HasValue)
                                    packageResponseModel.ExtraDiscountAmount = await deal.Amount.Value.RenderPriceValueAsync();

                                packageResponseModel.ExtraDiscountMaxAmount = deal.MaxAmount;
                            }

                        }

                    packageResultModel.Add(packageResponseModel);
                }


                model.Result = packageResultModel;

                foreach (var item in response.Result)
                {
                    foreach (var unit in item.Units)
                    {
                        unit.Price = await unit.Price.RenderPriceValueAsync();
                        unit.FinalPrice = await unit.FinalPrice.RenderPriceValueAsync();

                        if (unit.B2BPrice.HasValue)
                            unit.B2BPrice = await unit.B2BPrice.Value.RenderPriceValueAsync();
                    }

                    foreach (var opt in item.Options)
                        opt.Price = await opt.Price.RenderPriceValueAsync();


                }


                model.Success = true;
            }
            return model;
        }
        public async Task<ScheduleDateModel> PrepareSchedulesModelFactoryAsync(BaseResponseModel<List<ScheduleDateAM>> response, ScheduleDateModel model)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");

                return model;
            }
            else
            {
                model.Result = new List<ScheduleDateResultModel>();

                foreach (var item in response.Result)
                {
                    item.MinFinalPrice = await item.MinFinalPrice.RenderPriceValueAsync();
                    item.MinPrice = await item.MinPrice.RenderPriceValueAsync();
                    model.Result.Add(item.ToModel<ScheduleDateResultModel>());
                }
                var currency = await _workContext.GetWorkingCurrencyAsync();
                foreach (var item in model.Result)
                {
                    item.MinFinalPriceStr = await item.MinFinalPrice.RenderPriceAsync();

                    item.MinPriceStr = await item.MinPrice.RenderPriceAsync();

                    foreach (var time in item.Times)
                    {

                        time.Start = time.Start.GetTimeWithTimeZoneValue("+4:00");
                        time.End = time.End.GetTimeWithTimeZoneValue("+4:00");

                        time.StartStr = time.Start.ToString(Const.TimeFormatOne);
                        time.EndStr = time.End.ToString(Const.TimeFormatOne);

             

                        if (time.DurationInMinute.HasValue)
                            if (time.DurationInMinute.Value > 0)
                            {
                                if (time.DurationInMinute.Value >= 1440)
                                    time.DurationStr = $"{time.DurationInMinute.Value / 24 / 60} {await _localizationService.GetResourceAsync("common.days")}";

                                else if (time.DurationInMinute.Value >= 60)
                                    time.DurationStr = $"{time.DurationInMinute.Value / 60} {await _localizationService.GetResourceAsync("common.hours")}";
                                else
                                    time.DurationStr = $"{time.DurationInMinute.Value} {await _localizationService.GetResourceAsync("common.mins")}";
                            }


                        time.Available = true;
                        if (time.DurationInMinute.HasValue)
                        {
                            var totalMin = time.End.Subtract(time.Start).TotalMinutes;
                            if (time.DurationInMinute.Value >= 1440 || totalMin == time.DurationInMinute.Value)
                                time.Available = false;
                        }

                        if (time.DurationInMinute.HasValue)
                        {
                            if (time.Start.Date == time.End.Date)
                            {
                                time.Title = $"<div>{time.StartStr}&nbsp;</div>" +
                               $"<div>{await _localizationService.GetResourceAsync("OrderDetail.Duration")} <strong>{time.DurationStr}</strong> " +
                               $"{(time.Capacity.HasValue && time.Capacity.Value <= 5 ? $" - <strong>{string.Format(await _localizationService.GetResourceAsync("Schedule.Left"), time.Capacity.Value)}</strong>" : "")}</div>";

                            }
                            else if (time.End.Date == time.Start.AddDays(1).Date)
                            {
                                time.Title = $"<strong>{time.Start.ToString(Const.TimeFormatOne)} - {time.End.ToString(Const.TimeFormatOne)}</strong> ({await _localizationService.GetResourceAsync("scheduletime.nextday")}) " +
                                      $"{await _localizationService.GetResourceAsync("OrderDetail.Duration")} <strong>{time.DurationStr}</strong>  " +
                                      $"{(time.Capacity.HasValue && time.Capacity.Value <= 5 ? $" - <strong>{string.Format(await _localizationService.GetResourceAsync("Schedule.Left"), time.Capacity.Value)}</strong>" : "")}";
                            }
                            else
                            {
                                time.Title = $"{await _localizationService.GetResourceAsync("OrderDetail.Duration")} <strong>{time.DurationStr}</strong>  " +
                                             $"{(time.Capacity.HasValue && time.Capacity.Value <= 5 ? $" - <strong>{string.Format(await _localizationService.GetResourceAsync("Schedule.Left"), time.Capacity.Value)}</strong>" : "")}";
                            }
                        }
                        else
                        {
                            time.Title = $"<strong>{time.StartStr} - {time.EndStr}</strong>";

                        }

                    }
                }

                model.Success = true;
            }
            return model;
        }


        public async Task<ActivitySummeryModel> PrepareActivitySummeryModelFactoryAsync(
            BaseResponseModel<List<ActivitySummeryAM>> response,
            ActivitySummeryModel model,
            string source = null,
            string refName = null)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");

                return model;
            }
            else
            {
                model.Result = await PrepareActivitySummeryModelAsync(response.Result,false, source, refName);
                model.Result = response.Result;
                model.Success = true;
            }
            return model;
        }
        public async Task<ReletedActivityModel> PrepareRelatedActivitiesModelFactoryAsync(BaseResponseModel<List<ReletedActivityAM>> response, ReletedActivityModel model,int activitiesId)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");

                return model;
            }
            else
            {
                model.Result = new List<RelatedActivityResultModel>();

                foreach (var responseItem in response.Result)
                    model.Result.Add(responseItem.ToModel<RelatedActivityResultModel>());
                

                foreach (var itemModel in model.Result)
                    itemModel.Url = (await _apiHelper.GetActivitySeoSectionAsync(itemModel.Id, new Dictionary<string, string> { { LogType.Source, $"{(int)LogSource.Activity_Related}" }, {LogType.RefName, $"{activitiesId}" } })).Url;
;
                
                model.Success = true;
            }
            return model;
        }
        public async Task<ActivityModel> PrepareActivitiesDetailsModelFactoryAsync(BaseResponseModel<ActivityAM> response, ActivityModel model)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");
                return model;
            }
            else
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
               var activitySeoSection = await _apiHelper.GetActivitySeoSectionAsync(response.Result.Id);

                model.Result = response.Result.ToModel<ActivityResultModel>();

                model.Result.SeoSection = activitySeoSection.ToModel<SeoSectionModel>();

                //Prepare default meta title
                if (string.IsNullOrWhiteSpace(model.Result.SeoSection.Title))
                    if (!string.IsNullOrWhiteSpace(model.Result.Name))
                        if (model.Result.Name.Length > 55)
                        model.Result.SeoSection.Title = $"{model.Result.Name.Substring(0, 52)}...";
                    else
                        model.Result.SeoSection.Title = model.Result.Name;

                //Prepare default meta desc
                if (string.IsNullOrWhiteSpace(model.Result.SeoSection.Description))
                    if (!string.IsNullOrWhiteSpace(model.Result.Description))
                        if (model.Result.Description.Length > 150)
                            model.Result.SeoSection.Description = $"{model.Result.Description.Substring(0, 147)}...";
                        else
                            model.Result.SeoSection.Description = model.Result.Description;


                model.Result.CategoryUrl = (await _apiHelper.GetCategorySeoSectionAsync(response.Result.CategoryId)).Url;


                if (model.Result.Price.HasValue)
                {
                    model.Result.PriceValue = await model.Result.Price.Value.RenderPriceAsync();
                }
                if (model.Result.FinalPrice != null && model.Result.FinalPrice.HasValue)
                {
                    model.Result.FinalPriceValue = await model.Result.FinalPrice.Value.RenderPriceAsync();



                    var settings = await _apiHelper.RestSharpAsync<AppSettingAM>(_appSettings.Get<ApiConfig>().BaseUriCore, "/Home/AppSettings", HttpMethod.Get, IsCached: true);

                    if (settings.Result != null && settings.Success)
                    {
                        if ((double)model.Result.FinalPrice.Value > 0)
                        {
                            if (settings.Result.IsTabbyEnabled)
                            {
                                model.Result.TabbyPrice = await ((double)model.Result.FinalPrice.Value).RenderPriceValueAsync();
                                model.Result.TabbyPriceStr = await ((double)model.Result.FinalPrice.Value / 4).RenderPriceAsync();
                            }


                            if (settings.Result.IsTamaraEnabled)
                            {
                                model.Result.TamaraPrice = await ((double)model.Result.FinalPrice.Value).RenderPriceValueAsync();
                                model.Result.TamaraPriceStr = await ((double)model.Result.FinalPrice.Value / 4).RenderPriceAsync();
                            }

                            model.Result.ShowTabby = settings.Result.IsTabbyEnabled && !(_httpContextAccessor.HttpContext?.Request?.Cookies["source"] == "0");
                            model.Result.ShowTamara = settings.Result.IsTamaraEnabled && !(_httpContextAccessor.HttpContext?.Request?.Cookies["source"] == "0");

                        }
                    }
                }

                //prepare media
                for (int i = 0; i < model.Result.MediaUrls.Count; i++)
                {
                    model.Result.Media.Add(new MediaModel()
                    {
                        Url = model.Result.MediaUrls[i],
                        Alt = model.Result.MediaAlts.Any() ? model.Result.MediaAlts[i] ?? model.Result.MediaAlts[i] : ""
                    });
                }
                //md content
                foreach (var section in model.Result.Sections)
                {
                    section.BodyMd = Markdown.ToHtml(section.BodyMd);

                }

                //prepare video schema
                var videos = model.Result.Media.Where(v => v.Url.Contains(".mp4"));
                var images = model.Result.Media.Where(v => !v.Url.Contains(".mp4"));

                if (videos.Any())
                {
                    var schemavideo = new VideoObject();

                    var video = videos.FirstOrDefault();              
                    schemavideo.Name = model.Result.Name;
                    schemavideo.Description = model.Result.Description;

                    var imageObject = new List<Uri>();


                    var count = images.Count() > 3 ? 3 : images.Count();

                    foreach (var image in images.Take(count))
                    {
                        imageObject.Add(new Uri(image.Url));
                    }

                    schemavideo.ThumbnailUrl= imageObject;
                    schemavideo.UploadDate = response.Result.LastEditTime;
                    schemavideo.EmbedUrl = new Uri(model.Result.SeoSection.Url);
                    schemavideo.ContentUrl = new Uri(video.Url);
                    model.VideoSchema = schemavideo;
                }
          


                //prepare schema
                var schemaProduct = new Event();
                schemaProduct.Name = model.Result.Name;
                schemaProduct.Description = model.Result.Description;
                schemaProduct.Url = new Uri(model.Result.SeoSection.Url);
                schemaProduct.StartDate = DateTime.UtcNow;

                //location
                var loc = new Place();
                loc.Name= model.Result.Name;
                loc.Latitude = model.Result.Latitude;
                loc.Longitude = model.Result.Longitude;
                schemaProduct.Location = loc;

                //images 
                if (images.Any())
                schemaProduct.Image = images.Select(i => new Uri(i.Url)).ToList();


                if (model.Result.RatesDetails.Rate.HasValue && model.Result.RatesDetails.Rate > 0)
                    schemaProduct.AggregateRating = new AggregateRating()
                    {
                        RatingValue = model.Result.RatesDetails.Rate,
                        BestRating = 5,
                        WorstRating = 1,
                        RatingCount = model.Result.RatesDetails.RatesCount
                    };
                else
                    schemaProduct.AggregateRating = new AggregateRating()
                    {
                        RatingValue = 4.5,
                        BestRating = 5,
                        WorstRating = 1,
                        RatingCount = 1
                    };


                if (model.Result.FinalPrice.HasValue)
                    schemaProduct.Offers = new Offer()
                    {
                        Availability = (!model.Result.IsSoldout && model.Result.IsActive) ? ItemAvailability.InStock : ItemAvailability.SoldOut,
                        Url = new Uri(model.Result.SeoSection.Url),
                        Price = Convert.ToDecimal(model.Result.FinalPrice.Value),
                        PriceCurrency = (await _workContext.GetWorkingCurrencyAsync()).CurrencyCode
                    };

                model.ProductSchema = schemaProduct;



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
                    Name = model.Result.CategoryName,
                    Item = new Thing()
                    {
                        Id = new Uri((await _apiHelper.GetCategorySeoSectionAsync(response.Result.CategoryId)).Url)
                    }
                });

                listItemsNew.Add(new Schema.NET.ListItem()
                {

                    Position = 2,
                    Name = model.Result.Name,
                    Item = new Thing()
                    {
                        Id = new Uri((await _apiHelper.GetActivitySeoSectionAsync(model.Result.Id)).Url)
                    }
                });
                model.BreadcrumbSchema = schemaBreadcrumb;
                model.BreadcrumbSchema.ItemListElement = listItemsNew;

                model.Result.IsLogined = await _customerService.IsRegisteredAsync(customer);
                model.Success = true;
            }
            return model;
        }
        public async Task<ActivityReviewModel> PrepareActivityReviewsModelFactoryAsync(BaseResponseModel<List<ReviewAM>> response, ActivityReviewModel model)
        {
            if (!response.Success || response.Result == null)
            {
                model.Success = false;
                model.Message = await _localizationService.GetResourceAsync("Common.ResultNot200");
                return model;
            }
            else
            {
                model.Result = response.Result;
                model.Success = true;
            }
            return model;
        }

        public async Task<string> PrepareExtraDiscountCommandAsync(ExtraDiscountCommand command)
        {
            try
            {
                var queryString = System.Web.HttpUtility.ParseQueryString(string.Empty);

                queryString.Add("ActivityId", command.ActivityId > 0 ? command.ActivityId.ToString() : null);
                queryString.Add("Page", command.PageIndex > 0 ? command.PageIndex.ToString() : null);
                queryString.Add("PageSize", command.PageSize > 0 ? command.PageSize.ToString() : null);


                return queryString.ToString();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Exception on PrepareExtraDiscountcommand: {JsonSerializer.Serialize(command)}", ex);
                return "";
            }
        }

        public async Task<List<ActivitySummeryAM>> PrepareActivitySummeryModelAsync(
            List<ActivitySummeryAM> model,
            bool hasSchedulePromotion,
            string source = null,
            string refName = null)
        {
            foreach (var activity in model)
            {
                if (activity.Price.HasValue)
                    activity.PriceStr = await activity.Price.Value.RenderPriceAsync();

                if (activity.FinalPrice.HasValue)
                    activity.FinalPriceStr = await activity.FinalPrice.Value.RenderPriceAsync();
                var values = new Dictionary<string, string>();

                if (hasSchedulePromotion)
                    values.Add("promotion", "true");

                if (!string.IsNullOrWhiteSpace(source))
                    values.Add(LogType.Source, source);

                if (!string.IsNullOrWhiteSpace(refName))
                    values.Add(LogType.RefName, refName);

                if (string.IsNullOrWhiteSpace(activity.ThumbnailsAlt))
                    activity.ThumbnailsAlt = activity.Name;

                activity.ThumbnailsAlt = string.Format(await _localizationService.GetResourceAsync("Common.ImageAlt"), activity.ThumbnailsAlt);
                


                    activity.Url = (await _apiHelper.GetActivitySeoSectionAsync(activity.Id, values)).Url;

            }

            return model;
        }

        public async Task<List<ComboSummeryAM>> PrepareComboSummeryModelAsync(
            List<ComboSummeryAM> model,
            bool hasSchedulePromotion,
            string source = null,
            string refName = null)
        {
            foreach (var combo in model)
            {
                if (combo.Price.HasValue)
                    combo.PriceStr = await combo.Price.Value.RenderPriceAsync();

                if (combo.FinalPrice.HasValue)
                    combo.FinalPriceStr = await combo.FinalPrice.Value.RenderPriceAsync();
            }

            return model;
        }
    }

}