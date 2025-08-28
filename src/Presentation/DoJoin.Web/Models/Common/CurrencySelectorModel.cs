using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record CurrencySelectorModel : BaseDoJoinModel
{
    public CurrencySelectorModel()
    {
        AvailableCurrencies = new List<CurrencyModel>();
    }

    public IList<CurrencyModel> AvailableCurrencies { get; set; }

    public int CurrentCurrencyId { get; set; }
}