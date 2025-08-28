using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Discounts;

/// <summary>
/// Represents a discount category model
/// </summary>
public partial record DiscountCategoryModel : BaseDoJoinEntityModel
{
    #region Properties

    public int CategoryId { get; set; }

    public string CategoryName { get; set; }

    #endregion
}