using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents an custom html settings model
/// </summary>
public partial record CustomHtmlSettingsModel : BaseDoJoinModel, ISettingsModel
{
    #region Properties

    public int ActiveStoreScopeConfiguration { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.HeaderCustomHtml")]
    public string HeaderCustomHtml { get; set; }
    public bool HeaderCustomHtml_OverrideForStore { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.FooterCustomHtml")]
    public string FooterCustomHtml { get; set; }
    public bool FooterCustomHtml_OverrideForStore { get; set; }

    #endregion
}