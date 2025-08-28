using Microsoft.AspNetCore.Mvc;
using DoJoin.Core;
using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Catalog;
using DoJoin.Services.Orders;
using DoJoin.Services.Security;
using DoJoin.Services.Stores;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;
using DoJoin.Web.Infrastructure.Cache;

namespace DoJoin.Web.Components;

public partial class HomepageBestSellersViewComponent : DoJoinViewComponent
{
    protected readonly CatalogSettings _catalogSettings;
    protected readonly IAclService _aclService;
    protected readonly IOrderReportService _orderReportService;
    protected readonly IProductModelFactory _productModelFactory;
    protected readonly IProductService _productService;
    protected readonly IStaticCacheManager _staticCacheManager;
    protected readonly IStoreContext _storeContext;
    protected readonly IStoreMappingService _storeMappingService;

    public HomepageBestSellersViewComponent(CatalogSettings catalogSettings,
        IAclService aclService,
        IOrderReportService orderReportService,
        IProductModelFactory productModelFactory,
        IProductService productService,
        IStaticCacheManager staticCacheManager,
        IStoreContext storeContext,
        IStoreMappingService storeMappingService)
    {
        _catalogSettings = catalogSettings;
        _aclService = aclService;
        _orderReportService = orderReportService;
        _productModelFactory = productModelFactory;
        _productService = productService;
        _staticCacheManager = staticCacheManager;
        _storeContext = storeContext;
        _storeMappingService = storeMappingService;
    }

    public async Task<IViewComponentResult> InvokeAsync(int? productThumbPictureSize)
    {
        if (!_catalogSettings.ShowBestsellersOnHomepage || _catalogSettings.NumberOfBestsellersOnHomepage == 0)
            return Content("");

        //load and cache report
        var store = await _storeContext.GetCurrentStoreAsync();
        var report = await _staticCacheManager.GetAsync(
            _staticCacheManager.PrepareKeyForDefaultCache(DoJoinModelCacheDefaults.HomepageBestsellersIdsKey,
                store),
            async () => await (await _orderReportService.BestSellersReportAsync(
                storeId: store.Id,
                pageSize: _catalogSettings.NumberOfBestsellersOnHomepage)).ToListAsync());

        //load products
        var products = await (await _productService.GetProductsByIdsAsync(report.Select(x => x.ProductId).ToArray()))
            //ACL and store mapping
            .WhereAwait(async p => await _aclService.AuthorizeAsync(p) && await _storeMappingService.AuthorizeAsync(p))
            //availability dates
            .Where(p => _productService.ProductIsAvailable(p)).ToListAsync();

        if (!products.Any())
            return Content("");

        //prepare model
        var model = (await _productModelFactory.PrepareProductOverviewModelsAsync(products, true, true, productThumbPictureSize)).ToList();
        return View(model);
    }
}