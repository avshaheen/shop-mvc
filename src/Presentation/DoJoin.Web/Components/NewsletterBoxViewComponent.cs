using Microsoft.AspNetCore.Mvc;
using DoJoin.Core.Domain.Customers;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class NewsletterBoxViewComponent : DoJoinViewComponent
{
    protected readonly CustomerSettings _customerSettings;
    protected readonly INewsletterModelFactory _newsletterModelFactory;

    public NewsletterBoxViewComponent(CustomerSettings customerSettings, INewsletterModelFactory newsletterModelFactory)
    {
        _customerSettings = customerSettings;
        _newsletterModelFactory = newsletterModelFactory;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (_customerSettings.HideNewsletterBlock)
            return Content("");

        var model = await _newsletterModelFactory.PrepareNewsletterBoxModelAsync();
        return View(model);
    }
}