using Microsoft.AspNetCore.Mvc;
using DoJoin.Core.Domain.Orders;
using DoJoin.Services.Security;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class FlyoutShoppingCartViewComponent : DoJoinViewComponent
{
    protected readonly IPermissionService _permissionService;
    protected readonly IShoppingCartModelFactory _shoppingCartModelFactory;
    protected readonly ShoppingCartSettings _shoppingCartSettings;

    public FlyoutShoppingCartViewComponent(IPermissionService permissionService,
        IShoppingCartModelFactory shoppingCartModelFactory,
        ShoppingCartSettings shoppingCartSettings)
    {
        _permissionService = permissionService;
        _shoppingCartModelFactory = shoppingCartModelFactory;
        _shoppingCartSettings = shoppingCartSettings;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!_shoppingCartSettings.MiniShoppingCartEnabled)
            return Content("");

        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.EnableShoppingCart))
            return Content("");

        var model = await _shoppingCartModelFactory.PrepareMiniShoppingCartModelAsync();
        return View(model);
    }
}