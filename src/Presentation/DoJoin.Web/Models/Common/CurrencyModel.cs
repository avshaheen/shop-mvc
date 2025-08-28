using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record CurrencyModel : BaseDoJoinEntityModel
{
    public string Name { get; set; }

    public string CurrencySymbol { get; set; }
}