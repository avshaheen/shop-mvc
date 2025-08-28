using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Directory;

/// <summary>
/// Represents a currency exchange rate model
/// </summary>
public partial record CurrencyExchangeRateModel : BaseDoJoinModel
{
    #region Properties

    public string CurrencyCode { get; set; }

    public decimal Rate { get; set; }

    #endregion
}