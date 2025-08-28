using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a specification attribute option model
/// </summary>
public partial record SpecificationAttributeOptionModel : BaseDoJoinEntityModel, ILocalizedModel<SpecificationAttributeOptionLocalizedModel>
{
    #region Ctor

    public SpecificationAttributeOptionModel()
    {
        Locales = new List<SpecificationAttributeOptionLocalizedModel>();
    }

    #endregion

    #region Properties

    public int SpecificationAttributeId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.ColorSquaresRgb")]
    public string ColorSquaresRgb { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.EnableColorSquaresRgb")]
    public bool EnableColorSquaresRgb { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.NumberOfAssociatedProducts")]
    public int NumberOfAssociatedProducts { get; set; }

    public IList<SpecificationAttributeOptionLocalizedModel> Locales { get; set; }

    #endregion
}

public partial record SpecificationAttributeOptionLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.Name")]
    public string Name { get; set; }
}