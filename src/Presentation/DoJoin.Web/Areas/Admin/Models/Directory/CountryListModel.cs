using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Directory;

/// <summary>
/// Represents a country list model
/// </summary>
public partial record CountryListModel : BasePagedListModel<CountryModel>
{
}