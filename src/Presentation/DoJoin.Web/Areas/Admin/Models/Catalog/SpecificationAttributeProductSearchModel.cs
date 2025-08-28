using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a search model of products that use the specification attribute
/// </summary>
public partial record SpecificationAttributeProductSearchModel : BaseSearchModel
{
    #region Properties

    public int SpecificationAttributeId { get; set; }

    #endregion
}