using Microsoft.AspNetCore.Mvc;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;
using DoJoin.Web.Models.Checkout;

namespace DoJoin.Web.Components;

public partial class CheckoutProgressViewComponent : DoJoinViewComponent
{
    protected readonly ICheckoutModelFactory _checkoutModelFactory;

    public CheckoutProgressViewComponent(ICheckoutModelFactory checkoutModelFactory)
    {
        _checkoutModelFactory = checkoutModelFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync(CheckoutProgressStep step)
    {
        var model = await _checkoutModelFactory.PrepareCheckoutProgressModelAsync(step);
        return View(model);
    }
}