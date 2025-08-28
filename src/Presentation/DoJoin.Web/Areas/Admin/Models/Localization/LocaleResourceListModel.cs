using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Localization;

/// <summary>
/// Represents a locale resource list model
/// </summary>
public partial record LocaleResourceListModel : BasePagedListModel<LocaleResourceModel>
{
}