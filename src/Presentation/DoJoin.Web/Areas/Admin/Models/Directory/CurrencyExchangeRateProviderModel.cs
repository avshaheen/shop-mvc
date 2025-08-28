using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Directory;

/// <summary>
/// Represents a currency exchange rate provider model
/// </summary>
public partial record CurrencyExchangeRateProviderModel : BaseDoJoinModel
{
    #region Ctor

    public CurrencyExchangeRateProviderModel()
    {
        ExchangeRates = new List<CurrencyExchangeRateModel>();
        ExchangeRateProviders = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Currencies.Fields.CurrencyRateAutoUpdateEnabled")]
    public bool AutoUpdateEnabled { get; set; }

    public IList<CurrencyExchangeRateModel> ExchangeRates { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Currencies.Fields.ExchangeRateProvider")]
    public string ExchangeRateProvider { get; set; }
    public IList<SelectListItem> ExchangeRateProviders { get; set; }

    #endregion
}