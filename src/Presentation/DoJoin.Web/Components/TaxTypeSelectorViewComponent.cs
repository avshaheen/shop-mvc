using Microsoft.AspNetCore.Mvc;
using DoJoin.Core.Domain.Tax;
using DoJoin.Web.Factories;
using DoJoin.Web.Framework.Components;

namespace DoJoin.Web.Components;

public partial class TaxTypeSelectorViewComponent : DoJoinViewComponent
{
    protected readonly ICommonModelFactory _commonModelFactory;
    protected readonly TaxSettings _taxSettings;

    public TaxTypeSelectorViewComponent(ICommonModelFactory commonModelFactory,
        TaxSettings taxSettings)
    {
        _commonModelFactory = commonModelFactory;
        _taxSettings = taxSettings;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!_taxSettings.AllowCustomersToSelectTaxDisplayType)
            return Content("");

        var model = await _commonModelFactory.PrepareTaxTypeSelectorModelAsync();
        return View(model);
    }
}