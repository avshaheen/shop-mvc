using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a specification attribute group model
/// </summary>
public partial record SpecificationAttributeGroupModel : BaseDoJoinEntityModel, ILocalizedModel<SpecificationAttributeGroupLocalizedModel>
{
    #region Ctor

    public SpecificationAttributeGroupModel()
    {
        Locales = new List<SpecificationAttributeGroupLocalizedModel>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    public IList<SpecificationAttributeGroupLocalizedModel> Locales { get; set; }

    #endregion
}