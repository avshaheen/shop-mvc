using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.MultiFactorAuthentication;

/// <summary>
/// Represents an multi-factor authentication method model
/// </summary>
public partial record MultiFactorAuthenticationMethodModel : BaseDoJoinModel, IPluginModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Authentication.MultiFactorMethods.Fields.FriendlyName")]
    public string FriendlyName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Authentication.MultiFactorMethods.Fields.SystemName")]
    public string SystemName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Authentication.MultiFactorMethods.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Authentication.MultiFactorMethods.Fields.IsActive")]
    public bool IsActive { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Authentication.MultiFactorMethods.Configure")]
    public string ConfigurationUrl { get; set; }

    public string LogoUrl { get; set; }

    #endregion
}