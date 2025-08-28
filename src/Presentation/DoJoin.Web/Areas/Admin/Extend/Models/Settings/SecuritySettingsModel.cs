using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a security settings model
/// </summary>
public partial record SecuritySettingsModel : BaseDoJoinModel, ISettingsModel
{
    #region Properties


    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.IpBlackList")]
    public string IpBlackList { get; set; }

    #endregion
}