using Microsoft.AspNetCore.Mvc;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Catalog;
using DoJoin.Services.Security;
using DoJoin.Services.Stores;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;
using DoJoin.Web.Models.Catalog;

namespace DoJoin.Web.Components;

public partial class RecentlyViewedProductsBlockViewComponent : DoJoinViewComponent
{
    protected readonly CatalogSettings _catalogSettings;
    protected readonly IAclService _aclService;
    protected readonly IProductModelFactory _productModelFactory;
    protected readonly IProductService _productService;
    protected readonly IRecentlyViewedProductsService _recentlyViewedProductsService;
    protected readonly IStoreMappingService _storeMappingService;

    public RecentlyViewedProductsBlockViewComponent(CatalogSettings catalogSettings,
        IAclService aclService,
        IProductModelFactory productModelFactory,
        IProductService productService,
        IRecentlyViewedProductsService recentlyViewedProductsService,
        IStoreMappingService storeMappingService)
    {
        _catalogSettings = catalogSettings;
        _aclService = aclService;
        _productModelFactory = productModelFactory;
        _productService = productService;
        _recentlyViewedProductsService = recentlyViewedProductsService;
        _storeMappingService = storeMappingService;
    }

    public async Task<IViewComponentResult> InvokeAsync(int? productThumbPictureSize, bool? preparePriceModel)
    {
        if (!_catalogSettings.RecentlyViewedProductsEnabled)
            return Content("");

        var preparePictureModel = productThumbPictureSize.HasValue;
        var products = await (await _recentlyViewedProductsService.GetRecentlyViewedProductsAsync(_catalogSettings.RecentlyViewedProductsNumber))
            //ACL and store mapping
            .WhereAwait(async p => await _aclService.AuthorizeAsync(p) && await _storeMappingService.AuthorizeAsync(p))
            //availability dates
            .Where(p => _productService.ProductIsAvailable(p)).ToListAsync();

        if (!products.Any())
            return Content("");

        //prepare model
        var model = new List<ProductOverviewModel>();
        model.AddRange(await _productModelFactory.PrepareProductOverviewModelsAsync(products,
            preparePriceModel.GetValueOrDefault(),
            preparePictureModel,
            productThumbPictureSize));

        return View(model);
    }
}