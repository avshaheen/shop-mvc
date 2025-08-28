using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Tax;

/// <summary>
/// Represents a tax provider model
/// </summary>
public partial record TaxProviderModel : BaseDoJoinModel, IPluginModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Tax.Providers.Fields.FriendlyName")]
    public string FriendlyName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Tax.Providers.Fields.SystemName")]
    public string SystemName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Tax.Providers.Fields.IsPrimaryTaxProvider")]
    public bool IsPrimaryTaxProvider { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Tax.Providers.Configure")]
    public string ConfigurationUrl { get; set; }

    public string LogoUrl { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    #endregion
}