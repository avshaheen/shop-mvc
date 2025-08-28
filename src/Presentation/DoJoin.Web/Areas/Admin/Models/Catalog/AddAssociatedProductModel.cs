using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Catalog;

/// <summary>
/// Represents an associated product model to add to the product
/// </summary>
public partial record AddAssociatedProductModel : BaseDoJoinModel
{
    #region Ctor

    public AddAssociatedProductModel()
    {
        SelectedProductIds = new List<int>();
    }
    #endregion

    #region Properties

    public int ProductId { get; set; }

    public IList<int> SelectedProductIds { get; set; }

    #endregion
}