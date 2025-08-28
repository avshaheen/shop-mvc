using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents a product model to associate to the product attribute value
/// </summary>
public partial record AssociateProductToAttributeValueModel : BaseDoJoinModel
{
    #region Properties

    public int AssociatedToProductId { get; set; }

    #endregion
}