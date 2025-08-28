using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Localization;

/// <summary>
/// Represents a locale resource model
/// </summary>
public partial record LocaleResourceModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Languages.Resources.Fields.Name")]
    public string ResourceName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Languages.Resources.Fields.Value")]
    public string ResourceValue { get; set; }

    public int LanguageId { get; set; }

    #endregion
}