using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Shipping;

/// <summary>
/// Represents a pickup point provider model
/// </summary>
public partial record PickupPointProviderModel : BaseDoJoinModel, IPluginModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.PickupPointProviders.Fields.FriendlyName")]
    public string FriendlyName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.PickupPointProviders.Fields.SystemName")]
    public string SystemName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.PickupPointProviders.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.PickupPointProviders.Fields.IsActive")]
    public bool IsActive { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.PickupPointProviders.Fields.Logo")]
    public string LogoUrl { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.PickupPointProviders.Configure")]
    public string ConfigurationUrl { get; set; }

    #endregion
}