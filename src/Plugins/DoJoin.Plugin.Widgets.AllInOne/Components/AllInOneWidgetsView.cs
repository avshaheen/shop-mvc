using DoJoin.Core;
using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Core.Domain.Media;
using DoJoin.Plugin.Widgets.AllInOne.Domain;
using DoJoin.Plugin.Widgets.AllInOne.Infrastructure.Cache;
using DoJoin.Plugin.Widgets.AllInOne.Models;
using DoJoin.Plugin.Widgets.AllInOne.Services;
using DoJoin.Services.Catalog;
using DoJoin.Services.Customers;
using DoJoin.Services.Discounts;
using DoJoin.Services.Localization;
using DoJoin.Services.Media;
using DoJoin.Services.Orders;
using DoJoin.Services.Security;
using DoJoin.Services.Stores;
using DoJoin.Web.Factories;
using DoJoin.Web.Infrastructure.Cache;
using Microsoft.AspNetCore.Mvc;

namespace DoJoin.Plugin.Widgets.AllInOne.Components
{
    [ViewComponent(Name = "AllInOneWidgetsView")]
    public class AllInOneWidgetsView : ViewComponent
    {

        private readonly IAllInOneService _allInOneService;
        private readonly ILocalizationService _localizationService;
        private readonly IWebHelper _webHelper;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IWorkContext _workContext;
        private readonly IPictureService _pictureService;
        private readonly IStoreContext _storeContext;
        private readonly IProductModelFactory _productModelFactory;
        private readonly IProductService _productService;
        private readonly IOrderReportService _orderReportService;
        private readonly IAclService _aclService;
        private readonly IStoreMappingService _storeMappingService;
        private readonly IPriceCalculationService  _priceCalculationService;
        private readonly MediaSettings _mediaSettings;
        private readonly IDiscountService _discountService;
        private readonly ICustomerService _customerService;


        public AllInOneWidgetsView(
            IAllInOneService allInOneService,
            ILocalizationService localizationService,
            IWebHelper webHelper,
            IStaticCacheManager staticCacheManager,
            IWorkContext workContext,
            IPictureService pictureService,
            IStoreContext storeContext,
            IProductModelFactory productModelFactory,
            IProductService productService,
            IOrderReportService orderReportService,
            IAclService aclService,
            IStoreMappingService storeMappingService,
            IPriceCalculationService priceCalculationService,
            MediaSettings mediaSettings,
            IDiscountService discountService,
            ICustomerService customerService
            )
        {

            _allInOneService = allInOneService;
            _localizationService = localizationService;
            _webHelper = webHelper;
            _staticCacheManager = staticCacheManager;
            _staticCacheManager = staticCacheManager;
            _workContext = workContext;
            _pictureService = pictureService;
            _storeContext = storeContext;
            _productModelFactory = productModelFactory;
            _productService = productService;
            _orderReportService = orderReportService;
            _aclService = aclService;
            _storeMappingService = storeMappingService;
            _priceCalculationService = priceCalculationService;
            _mediaSettings = mediaSettings;
            _discountService = discountService;
            _customerService = customerService;

        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync(string widgetZone, int? productThumbPictureSize = null)
        {
            var model = new List<AllInOneViewModel>();

            var allInOnesByWidgetZones = await _allInOneService.GetAllInOnesByWidgetZonesAsync(widgetZone);

            //If a size has been set in the view, we use it in priority
            var pictureSize = productThumbPictureSize ?? _mediaSettings.ProductThumbPictureSize;

            foreach (var WidgetZone in allInOnesByWidgetZones)
            {
                var WidgetModel = new AllInOneViewModel();
                WidgetModel.Title = await _localizationService.GetLocalizedAsync(WidgetZone, w => w.Name);

                var currentStore = await _storeContext.GetCurrentStoreAsync();
                var allInOnePicturepictureSize = WidgetZone.PictureSize;

                //prepare picture model
                var AllInOnePictureCacheKey = _staticCacheManager.PrepareKeyForDefaultCache(CacheDefaults.AllInOnePictureModelKey, WidgetZone,
                    allInOnePicturepictureSize, true, await _workContext.GetWorkingLanguageAsync(), _webHelper.IsCurrentConnectionSecured(),
                    currentStore);

                WidgetModel.PictureModel = await _staticCacheManager.GetAsync(AllInOnePictureCacheKey, async () =>
                {
                    var picture = await _pictureService.GetPictureByIdAsync(WidgetZone.PictureId);
                    string fullSizeImageUrl, imageUrl;

                    (fullSizeImageUrl, picture) = await _pictureService.GetPictureUrlAsync(picture);
                    (imageUrl, _) = await _pictureService.GetPictureUrlAsync(picture, allInOnePicturepictureSize);

                    var pictureModel = new PictureModel
                    {
                        FullSizeImageUrl = fullSizeImageUrl,
                        ImageUrl = imageUrl,
                        Title = WidgetModel.Title,
                        AlternateText = WidgetModel.Title
                    };

                    return pictureModel;
                });

                switch (WidgetZone.WidgetTypeId)
                {
                    case ((int)WidgetTypeEnum.CategoryProducts):
                        {
                            //load products
                            var CategoryProducts = await (await _productService.SearchProductsAsync(
                                categoryIds: new List<int> { WidgetZone.CategoryId },
                                pageSize: (WidgetZone.ItemNumber > 15) ? 15 : WidgetZone.ItemNumber,
                                orderBy: ProductSortingEnum.PriceDesc,
                                JustHasStock: !WidgetZone.ShowOutOfStockProducts))
                            //ACL and store mapping
                            .WhereAwait(async p => await _aclService.AuthorizeAsync(p) && await _storeMappingService.AuthorizeAsync(p))
                            //availability dates
                            .Where(p => _productService.ProductIsAvailable(p)).ToListAsync();

                            //prepare model
                            WidgetModel.ProductsList = (await _productModelFactory.PrepareProductOverviewModelsAsync(CategoryProducts, true, true, pictureSize)).ToList();
                            WidgetModel.ViewName = "_CategoryProducts";
                            model.Add(WidgetModel);
                            break;
                        }
                    case ((int)WidgetTypeEnum.ManufactureProducts):
                        {
                            //load products
                            var ManufacturerProducts = await (await _productService.SearchProductsAsync(
                                manufacturerIds: new List<int> { WidgetZone.ManufactureId }, 
                                pageSize: (WidgetZone.ItemNumber > 15) ? 15 : WidgetZone.ItemNumber,
                                orderBy: ProductSortingEnum.PriceDesc,
                                JustHasStock: !WidgetZone.ShowOutOfStockProducts))
                            //ACL and store mapping
                            .WhereAwait(async p => await _aclService.AuthorizeAsync(p) && await _storeMappingService.AuthorizeAsync(p))

                            //availability dates
                            .Where(p => _productService.ProductIsAvailable(p)).ToListAsync();

                            //prepare model
                            WidgetModel.ProductsList = (await _productModelFactory.PrepareProductOverviewModelsAsync(ManufacturerProducts, true, true, pictureSize)).ToList();


                            WidgetModel.ViewName = "_ManufactureProducts";
                            model.Add(WidgetModel);
                            break;
                        }
                    case ((int)WidgetTypeEnum.MostViewedProducts):
                        {
                            //load products
                            var MostViewedProducts = await (await _productService.SearchProductsAsync(
                                orderBy: ProductSortingEnum.NameDesc,
                                pageSize: (WidgetZone.ItemNumber > 15) ? 15 : WidgetZone.ItemNumber,
                                JustHasStock: !WidgetZone.ShowOutOfStockProducts))

                            //ACL and store mapping
                            .WhereAwait(async p => await _aclService.AuthorizeAsync(p) && await _storeMappingService.AuthorizeAsync(p))

                            //availability dates
                            .Where(p => _productService.ProductIsAvailable(p)).ToListAsync();

                            //prepare model
                            WidgetModel.ProductsList = (await _productModelFactory.PrepareProductOverviewModelsAsync(MostViewedProducts, true, true, pictureSize)).ToList();

                            WidgetModel.ViewName = "_MostViewedProducts";
                            model.Add(WidgetModel);
                            break;
                        }
                    case ((int)WidgetTypeEnum.NewProducts):
                        {
                            //load products
                            var NewProducts = await (await _productService.SearchProductsAsync(
                                orderBy: ProductSortingEnum.CreatedOn,
                                pageSize: (WidgetZone.ItemNumber > 15) ? 15 : WidgetZone.ItemNumber,
                                JustHasStock: !WidgetZone.ShowOutOfStockProducts))
                            //ACL and store mapping
                            .WhereAwait(async p => await _aclService.AuthorizeAsync(p) && await _storeMappingService.AuthorizeAsync(p))

                            //availability dates
                            .Where(p => _productService.ProductIsAvailable(p)).ToListAsync();

                            //prepare model
                            WidgetModel.ProductsList = (await _productModelFactory.PrepareProductOverviewModelsAsync(NewProducts, true, true, pictureSize)).ToList();

                            WidgetModel.ViewName = "_NewProducts";
                            model.Add(WidgetModel);
                            break;
                        }
                    case ((int)WidgetTypeEnum.SelectedProductsViewer):
                        {
                            //load products
                            var SeletedProducts = await (await _productService.GetAllProductsDisplayedOnHomepageAsync())
                            //ACL and store mapping
                            .WhereAwait(async p => await _aclService.AuthorizeAsync(p) && await _storeMappingService.AuthorizeAsync(p))

                            //has stock 
                            .WhereAwait(async p => (!WidgetZone.ShowOutOfStockProducts? await _productService.ProductInStockAsync(p):true))

                            //availability dates
                            .Where(p => _productService.ProductIsAvailable(p)).ToListAsync();
                            SeletedProducts = SeletedProducts.Take((WidgetZone.ItemNumber > 15) ? 15 : WidgetZone.ItemNumber).ToList();
                            
                            //prepare model
                            WidgetModel.ProductsList = (await _productModelFactory.PrepareProductOverviewModelsAsync(SeletedProducts, true, true, pictureSize)).ToList();

                            WidgetModel.ViewName = "_SelectedProductsViewer";
                            model.Add(WidgetModel);
                            break;
                        }
                    case ((int)WidgetTypeEnum.SimpleHtmlText):
                    case ((int)WidgetTypeEnum.SimpleText):
                        {
                            WidgetModel.HtmlCode += WidgetZone.HtmlCode;
                            WidgetModel.ViewName = "_SimpleHtmlText";
                            WidgetModel.HtmlCode = await CommonHelper.ParseStringComponentTagToStringAsync(WidgetModel.HtmlCode);
                            model.Add(WidgetModel);
                            break;
                        }

                    case ((int)WidgetTypeEnum.TopRatedProducts):
                        {
                            //load products
                            var ListOfProductReviews = (await _productService.GetAllProductReviewsAsync(approved: true)).OrderBy(pr => pr.Rating).Select(p => p.ProductId).Distinct();

                            var ProductReviewsList = await (await _productService.GetProductsByIdsAsync(ListOfProductReviews.ToArray()))
                            //ACL and store mapping
                            .WhereAwait(async p => await _aclService.AuthorizeAsync(p) && await _storeMappingService.AuthorizeAsync(p))

                            //has stock 
                            .WhereAwait(async p => (!WidgetZone.ShowOutOfStockProducts ? await _productService.ProductInStockAsync(p) : true))

                            //availability dates
                            .Where(p => _productService.ProductIsAvailable(p)).ToListAsync();

                            ProductReviewsList = ProductReviewsList.Take((WidgetZone.ItemNumber > 15) ? 15 : WidgetZone.ItemNumber).ToList();

                            //prepare model
                            WidgetModel.ProductsList = (await _productModelFactory.PrepareProductOverviewModelsAsync(ProductReviewsList, true, true, pictureSize)).ToList();

                            WidgetModel.ViewName = "_TopRatedProducts";
                            model.Add(WidgetModel);
                            break;
                        }

                    case ((int)WidgetTypeEnum.HasDiscount):
                        {
                            //load products
                            var allHaslDiscountProducts = await _productService.GetProductsWithAppliedDiscountAsync();
                            var products = new List<Product>();

                            foreach (var product in allHaslDiscountProducts)
                            {
                                var DiscountProductMappings = await _productService.GetAllDiscountsAppliedToProductAsync(product.Id);
                                foreach (var discountProductMappings in DiscountProductMappings)
                                {
                                    var discount = await _discountService.GetDiscountByIdAsync(discountProductMappings.DiscountId);
                                    var customer = await _workContext.GetCurrentCustomerAsync();
                                    var couponCodesToValidate = await _customerService.ParseAppliedDiscountCouponCodesAsync(customer);

                                    var result = await _discountService.ValidateDiscountAsync(discount, await _workContext.GetCurrentCustomerAsync(), couponCodesToValidate);
                                    if (result.IsValid)
                                        products.Add(product);          
                                }
                            };

                            //ACL and store mappin
                           await allHaslDiscountProducts.WhereAwait(async p => await _aclService.AuthorizeAsync(p) && await _storeMappingService.AuthorizeAsync(p))

                            //availability dates
                            .Where(p => _productService.ProductIsAvailable(p))

                            //has stock 
                            .WhereAwait(async p => (!WidgetZone.ShowOutOfStockProducts ? await _productService.ProductInStockAsync(p) : true))

                            .ToListAsync();
                            products = products.Take((WidgetZone.ItemNumber > 15) ? 15 : WidgetZone.ItemNumber).ToList();
                            //prepare model
                            WidgetModel.ProductsList = (await _productModelFactory.PrepareProductOverviewModelsAsync(products, true, true, pictureSize)).ToList();
                            WidgetModel.ViewName = "_HasDiscount";
                            model.Add(WidgetModel);
                            break;
                        }

                    case ((int)WidgetTypeEnum.BestSellers):
                        {
                            //load and cache report
                            var report = (await _staticCacheManager.GetAsync(_staticCacheManager.PrepareKeyForDefaultCache(DoJoinModelCacheDefaults.HomepageBestsellersIdsKey, await _storeContext.GetCurrentStoreAsync()),
                                async () => await _orderReportService.BestSellersReportAsync(
                                        storeId: (await _storeContext.GetCurrentStoreAsync()).Id,
                                        pageSize: (WidgetZone.ItemNumber > 15) ? 15 : WidgetZone.ItemNumber )))
                                    .ToList();

                            //load products
                            var products = await (await _productService.GetProductsByIdsAsync(report.Select(x => x.ProductId).ToArray()))
                            //ACL and store mapping
                            .WhereAwait(async p => await _aclService.AuthorizeAsync(p) && await _storeMappingService.AuthorizeAsync(p))

                            //has stock 
                            .WhereAwait(async p => (!WidgetZone.ShowOutOfStockProducts ? await _productService.ProductInStockAsync(p) : true))

                            //availability dates
                            .Where(p => _productService.ProductIsAvailable(p)).ToListAsync();
                            products = products.Take((WidgetZone.ItemNumber > 15) ? 15 : WidgetZone.ItemNumber).ToList();
                            //prepare model
                            WidgetModel.ProductsList = (await _productModelFactory.PrepareProductOverviewModelsAsync(products, true, true, pictureSize)).ToList();
                            WidgetModel.ViewName = "_BestSellers";
                            model.Add(WidgetModel);
                            break;
                        }
                }

            }

            return View(model);
        }

    }
}
