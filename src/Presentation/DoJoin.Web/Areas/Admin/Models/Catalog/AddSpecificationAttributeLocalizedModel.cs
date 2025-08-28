using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents an add specification attribute localized model
/// </summary>
public partial record AddSpecificationAttributeLocalizedModel : ILocalizedLocaleModel
{
    public int LanguageId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.SpecificationAttributes.Fields.CustomValue")]
    public string ValueRaw { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Products.SpecificationAttributes.Fields.CustomValue")]
    public string Value { get; set; }
}