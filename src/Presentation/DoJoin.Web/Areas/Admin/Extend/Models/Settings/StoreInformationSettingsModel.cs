using System.ComponentModel.DataAnnotations;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents a store information settings model
/// </summary>
public partial record StoreInformationSettingsModel : BaseDoJoinModel, ISettingsModel
{


    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.LinkedInLink")]
    public string LinkedInLink { get; set; }
    public bool LinkedInLink_OverrideForStore { get; set; }


    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.WhatsAppLink")]
    public string WhatsAppLink { get; set; }
    public bool WhatsAppLink_OverrideForStore { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.AppleStoreLink")]
    public string AppleStoreLink { get; set; }
    public bool AppleStoreLink_OverrideForStore { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.GooglePlayStoreLink")]
    public string GooglePlayStoreLink { get; set; }
    public bool GooglePlayStoreLink_OverrideForStore { get; set; }
}