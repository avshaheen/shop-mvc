using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Tax;

/// <summary>
/// Represents a tax configuration model
/// </summary>
public partial record TaxConfigurationModel : BaseDoJoinModel
{
    #region Ctor

    public TaxConfigurationModel()
    {
        TaxProviders = new TaxProviderSearchModel();
        TaxCategories = new TaxCategorySearchModel();
    }

    #endregion

    #region Properties

    public TaxProviderSearchModel TaxProviders { get; set; }

    public TaxCategorySearchModel TaxCategories { get; set; }

    #endregion
}