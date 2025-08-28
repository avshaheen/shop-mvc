using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Discounts;

/// <summary>
/// Represents a discount product model
/// </summary>
public partial record DiscountProductModel : BaseDoJoinEntityModel
{
    #region Properties

    public int ProductId { get; set; }

    public string ProductName { get; set; }

    #endregion
}