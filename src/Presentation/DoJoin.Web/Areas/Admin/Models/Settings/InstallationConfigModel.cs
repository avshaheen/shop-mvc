using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents an installation configuration model
/// </summary>
public partial record InstallationConfigModel : BaseDoJoinModel, IConfigModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Installation.DisableSampleData")]
    public bool DisableSampleData { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Installation.DisabledPlugins")]
    public string DisabledPlugins { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Installation.InstallRegionalResources")]
    public bool InstallRegionalResources { get; set; }

    #endregion
}