using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Catalog;

/// <summary>
/// Represents a specification attribute model
/// </summary>
public partial record ProductSpecificationAttributeModel : BaseDoJoinEntityModel
{
    #region Properties

    /// <summary>
    /// Gets or sets the name
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the values
    /// </summary>
    public IList<ProductSpecificationAttributeValueModel> Values { get; set; }

    #endregion

    #region Ctor

    public ProductSpecificationAttributeModel()
    {
        Values = new List<ProductSpecificationAttributeValueModel>();
    }

    #endregion
}