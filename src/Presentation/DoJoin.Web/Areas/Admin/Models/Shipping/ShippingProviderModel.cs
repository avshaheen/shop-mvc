using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Shipping;

/// <summary>
/// Represents a shipping provider model
/// </summary>
public partial record ShippingProviderModel : BaseDoJoinModel, IPluginModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Providers.Fields.FriendlyName")]
    public string FriendlyName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Providers.Fields.SystemName")]
    public string SystemName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Providers.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Providers.Fields.IsActive")]
    public bool IsActive { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Providers.Fields.Logo")]
    public string LogoUrl { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Shipping.Providers.Configure")]
    public string ConfigurationUrl { get; set; }

    #endregion
}