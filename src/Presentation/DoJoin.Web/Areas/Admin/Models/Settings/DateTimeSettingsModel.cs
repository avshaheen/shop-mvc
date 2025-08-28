using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a date time settings model
/// </summary>
public partial record DateTimeSettingsModel : BaseDoJoinModel, ISettingsModel
{
    #region Ctor

    public DateTimeSettingsModel()
    {
        AvailableTimeZones = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    public int ActiveStoreScopeConfiguration { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AllowCustomersToSetTimeZone")]
    public bool AllowCustomersToSetTimeZone { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.DefaultStoreTimeZone")]
    public string DefaultStoreTimeZoneId { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.DefaultStoreTimeZone")]
    public IList<SelectListItem> AvailableTimeZones { get; set; }

    #endregion
}