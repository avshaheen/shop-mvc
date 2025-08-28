using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a plugin configuration model
/// </summary>
public partial record PluginConfigModel : BaseDoJoinModel, IConfigModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Plugin.UseUnsafeLoadAssembly")]
    public bool UseUnsafeLoadAssembly { get; set; }

    #endregion
}