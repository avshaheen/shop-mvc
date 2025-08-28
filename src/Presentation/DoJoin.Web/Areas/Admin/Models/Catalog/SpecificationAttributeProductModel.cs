using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a model of products that use the specification attribute
/// </summary>
public partial record SpecificationAttributeProductModel : BaseDoJoinEntityModel
{
    #region Properties

    public int SpecificationAttributeId { get; set; }

    public int ProductId { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.UsedByProducts.Product")]
    public string ProductName { get; set; }

    [DoJoinResourceDisplayName("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.UsedByProducts.Published")]
    public bool Published { get; set; }

    #endregion
}