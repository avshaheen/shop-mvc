using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product tag model
/// </summary>
public partial record ProductTagModel : BaseDoJoinEntityModel, ILocalizedModel<ProductTagLocalizedModel>
{
    #region Ctor

    public ProductTagModel()
    {
        Locales = new List<ProductTagLocalizedModel>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Catalog.ProductTags.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductTags.Fields.ProductCount")]
    public int ProductCount { get; set; }

    public IList<ProductTagLocalizedModel> Locales { get; set; }

    #endregion
}

public partial record ProductTagLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.ProductTags.Fields.Name")]
    public string Name { get; set; }
}