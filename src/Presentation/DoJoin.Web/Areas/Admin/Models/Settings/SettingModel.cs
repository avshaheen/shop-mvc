using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a setting model
/// </summary>
public partial record SettingModel : BaseDoJoinEntityModel
{
    #region Ctor

    public SettingModel()
    {
        AvailableStores = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.AllSettings.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.AllSettings.Fields.Value")]
    public string Value { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.AllSettings.Fields.StoreName")]
    public string Store { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.AllSettings.Fields.Store")]
    public int StoreId { get; set; }
    public IList<SelectListItem> AvailableStores { get; set; }

    #endregion
}