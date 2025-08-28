using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents WebOptimizer config model
/// </summary>
public partial record WebOptimizerConfigModel : BaseDoJoinModel, IConfigModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.WebOptimizer.EnableJavaScriptBundling")]
    public bool EnableJavaScriptBundling { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.WebOptimizer.EnableCssBundling")]
    public bool EnableCssBundling { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.WebOptimizer.EnableDiskCache")]
    public bool EnableDiskCache { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.WebOptimizer.CacheDirectory")]
    public string CacheDirectory { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.WebOptimizer.JavaScriptBundleSuffix")]
    public string JavaScriptBundleSuffix { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.AppSettings.WebOptimizer.CssBundleSuffix")]
    public string CssBundleSuffix { get; set; }

    #endregion
}