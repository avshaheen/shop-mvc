using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Localization;

/// <summary>
/// Represents a language list model
/// </summary>
public partial record LanguageListModel : BasePagedListModel<LanguageModel>
{
}