using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a setting search model
/// </summary>
public partial record SettingSearchModel : BaseSearchModel
{
    #region Ctor

    public SettingSearchModel()
    {
        AddSetting = new SettingModel();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.AllSettings.SearchSettingName")]
    public string SearchSettingName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.AllSettings.SearchSettingValue")]
    public string SearchSettingValue { get; set; }

    public SettingModel AddSetting { get; set; }

    #endregion
}