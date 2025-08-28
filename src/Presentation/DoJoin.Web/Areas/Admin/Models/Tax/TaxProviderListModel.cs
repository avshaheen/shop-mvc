using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Tax;

/// <summary>
/// Represents a tax provider list model
/// </summary>
public partial record TaxProviderListModel : BasePagedListModel<TaxProviderModel>
{
}