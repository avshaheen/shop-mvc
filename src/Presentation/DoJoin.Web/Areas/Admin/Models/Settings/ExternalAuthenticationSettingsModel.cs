using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Settings;

/// <summary>
/// Represents an external authentication settings model
/// </summary>
public partial record ExternalAuthenticationSettingsModel : BaseDoJoinModel, ISettingsModel
{
    #region Properties

    public int ActiveStoreScopeConfiguration { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Settings.CustomerUser.AllowCustomersToRemoveAssociations")]
    public bool AllowCustomersToRemoveAssociations { get; set; }

    #endregion
}