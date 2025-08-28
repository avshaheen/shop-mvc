using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a specification attribute localized model
/// </summary>
public partial record SpecificationAttributeLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Fields.Name")]
    public string Name { get; set; }
}