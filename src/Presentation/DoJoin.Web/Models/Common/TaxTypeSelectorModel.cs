using DoJoin.Core.Domain.Tax;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Common;

public partial record TaxTypeSelectorModel : BaseDoJoinModel
{
    public TaxDisplayType CurrentTaxType { get; set; }
}