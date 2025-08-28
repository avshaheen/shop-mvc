using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a setting mode model
/// </summary>
public partial record SettingModeModel : BaseDoJoinModel
{
    #region Properties

    public string ModeName { get; set; }

    public bool Enabled { get; set; }

    #endregion
}