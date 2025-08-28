using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a security settings model
/// </summary>
public partial record SecuritySettingsModel : BaseDoJoinModel, ISettingsModel
{
    #region Properties

    public int ActiveStoreScopeConfiguration { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.EncryptionKey")]
    public string EncryptionKey { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.AdminAreaAllowedIpAddresses")]
    public string AdminAreaAllowedIpAddresses { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.HoneypotEnabled")]
    public bool HoneypotEnabled { get; set; }

    #endregion
}