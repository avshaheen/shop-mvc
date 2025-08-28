using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Plugins;

/// <summary>
/// Represents a plugin model that is used for admin navigation
/// </summary>
public partial record AdminNavigationPluginModel : BaseDoJoinModel
{
    #region Properties

    public string FriendlyName { get; set; }

    public string ConfigurationUrl { get; set; }

    #endregion
}