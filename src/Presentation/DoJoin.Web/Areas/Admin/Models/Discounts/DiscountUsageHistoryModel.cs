using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Discounts;

/// <summary>
/// Represents a discount usage history model
/// </summary>
public partial record DiscountUsageHistoryModel : BaseDoJoinEntityModel
{
    #region Properties

    public int DiscountId { get; set; }

    public int OrderId { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Discounts.History.CustomOrderNumber")]
    public string CustomOrderNumber { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Discounts.History.OrderTotal")]
    public string OrderTotal { get; set; }

    [DoJoinResourceDisplayName("Admin.Promotions.Discounts.History.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    #endregion
}