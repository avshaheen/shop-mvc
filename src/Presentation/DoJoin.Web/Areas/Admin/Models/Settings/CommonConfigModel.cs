using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a common configuration model
/// </summary>
public partial record CommonConfigModel : BaseDoJoinModel, IConfigModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.DisplayFullErrorStack")]
    public bool DisplayFullErrorStack { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.UserAgentStringsPath")]
    public string UserAgentStringsPath { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.CrawlerOnlyUserAgentStringsPath")]
    public string CrawlerOnlyUserAgentStringsPath { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.CrawlerOnlyAdditionalUserAgentStringsPath")]
    public string CrawlerOnlyAdditionalUserAgentStringsPath { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.UseSessionStateTempDataProvider")]
    public bool UseSessionStateTempDataProvider { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.ScheduleTaskRunTimeout")]
    [UIHint("Int32Nullable")]
    public int? ScheduleTaskRunTimeout { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.StaticFilesCacheControl")]
    public string StaticFilesCacheControl { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.PluginStaticFileExtensionsBlacklist")]
    public string PluginStaticFileExtensionsBlacklist { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.ServeUnknownFileTypes")]
    public bool ServeUnknownFileTypes { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.UseAutofac")]
    public bool UseAutofac { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.PermitLimit")]
    public int PermitLimit { get; set; } = 0;

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.QueueCount")]
    public int QueueCount { get; set; } = 0;

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.Common.RejectionStatusCode")]
    public int RejectionStatusCode { get; set; } = 503;

    #endregion
}