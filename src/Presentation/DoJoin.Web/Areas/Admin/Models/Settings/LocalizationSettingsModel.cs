using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a localization settings model
/// </summary>
public partial record LocalizationSettingsModel : BaseDoJoinModel, ISettingsModel
{
    #region Properties

    public int ActiveStoreScopeConfiguration { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.UseImagesForLanguageSelection")]
    public bool UseImagesForLanguageSelection { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.SeoFriendlyUrlsForLanguagesEnabled")]
    public bool SeoFriendlyUrlsForLanguagesEnabled { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.AutomaticallyDetectLanguage")]
    public bool AutomaticallyDetectLanguage { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.LoadAllLocaleRecordsOnStartup")]
    public bool LoadAllLocaleRecordsOnStartup { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.LoadAllLocalizedPropertiesOnStartup")]
    public bool LoadAllLocalizedPropertiesOnStartup { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.LoadAllUrlRecordsOnStartup")]
    public bool LoadAllUrlRecordsOnStartup { get; set; }

    #endregion
}