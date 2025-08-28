using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a specification attribute model
/// </summary>
public partial record SpecificationAttributeModel : BaseDoJoinEntityModel, ILocalizedModel<SpecificationAttributeLocalizedModel>
{
    #region Ctor

    public SpecificationAttributeModel()
    {
        AvailableGroups = new List<SelectListItem>();
        Locales = new List<SpecificationAttributeLocalizedModel>();
        SpecificationAttributeOptionSearchModel = new SpecificationAttributeOptionSearchModel();
        SpecificationAttributeProductSearchModel = new SpecificationAttributeProductSearchModel();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Fields.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Fields.SpecificationAttributeGroup")]
    public int? SpecificationAttributeGroupId { get; set; }

    public IList<SelectListItem> AvailableGroups { get; set; }

    public IList<SpecificationAttributeLocalizedModel> Locales { get; set; }

    public SpecificationAttributeOptionSearchModel SpecificationAttributeOptionSearchModel { get; set; }

    public SpecificationAttributeProductSearchModel SpecificationAttributeProductSearchModel { get; set; }

    #endregion
}