using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a minification settings model
/// </summary>
public partial record MinificationSettingsModel : BaseDoJoinModel, ISettingsModel
{
    #region Properties

    public int ActiveStoreScopeConfiguration { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.EnableHtmlMinification")]
    public bool EnableHtmlMinification { get; set; }
    public bool EnableHtmlMinification_OverrideForStore { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.UseResponseCompression")]
    public bool UseResponseCompression { get; set; }
    public bool UseResponseCompression_OverrideForStore { get; set; }

    #endregion

}