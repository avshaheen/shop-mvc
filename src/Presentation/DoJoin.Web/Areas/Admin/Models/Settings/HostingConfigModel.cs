using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a hosting configuration model
/// </summary>
public partial record HostingConfigModel : BaseDoJoinModel, IConfigModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Hosting.UseProxy")]
    public bool UseProxy { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Hosting.ForwardedForHeaderName")]
    public string ForwardedForHeaderName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Hosting.ForwardedProtoHeaderName")]
    public string ForwardedProtoHeaderName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Hosting.KnownProxies")]
    public string KnownProxies { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Hosting.KnownNetworks")]
    public string KnownNetworks { get; set; }
    #endregion
}