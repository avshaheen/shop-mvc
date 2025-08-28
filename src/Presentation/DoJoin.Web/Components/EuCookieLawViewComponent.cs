using Microsoft.AspNetCore.Mvc;
using DoJoin.Core;
using DoJoin.Core.Domain;
using DoJoin.Core.Domain.Customers;
using DoJoin.Core.Http;
using DoJoin.Services.Common;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class EuCookieLawViewComponent : DoJoinViewComponent
{
    protected readonly IGenericAttributeService _genericAttributeService;
    protected readonly IStoreContext _storeContext;
    protected readonly IWorkContext _workContext;
    protected readonly StoreInformationSettings _storeInformationSettings;

    public EuCookieLawViewComponent(IGenericAttributeService genericAttributeService,
        IStoreContext storeContext,
        IWorkContext workContext,
        StoreInformationSettings storeInformationSettings)
    {
        _genericAttributeService = genericAttributeService;
        _storeContext = storeContext;
        _workContext = workContext;
        _storeInformationSettings = storeInformationSettings;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!_storeInformationSettings.DisplayEuCookieLawWarning)
            //disabled
            return Content("");

        //ignore search engines because some pages could be indexed with the EU cookie as description
        var customer = await _workContext.GetCurrentCustomerAsync();
        if (customer.IsSearchEngineAccount())
            return Content("");

        var store = await _storeContext.GetCurrentStoreAsync();

        if (await _genericAttributeService.GetAttributeAsync<bool>(customer, DoJoinCustomerDefaults.EuCookieLawAcceptedAttribute, store.Id))
            //already accepted
            return Content("");

        //ignore notification?
        //right now it's used during logout so popup window is not displayed twice
        if (TempData[$"{DoJoinCookieDefaults.Prefix}{DoJoinCookieDefaults.IgnoreEuCookieLawWarning}"] != null && Convert.ToBoolean(TempData[$"{DoJoinCookieDefaults.Prefix}{DoJoinCookieDefaults.IgnoreEuCookieLawWarning}"]))
            return Content("");

        return View();
    }
}