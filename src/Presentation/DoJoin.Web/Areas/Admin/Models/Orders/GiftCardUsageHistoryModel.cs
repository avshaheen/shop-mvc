using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a gift card usage history model
/// </summary>
public partial record GiftCardUsageHistoryModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.GiftCards.History.UsedValue")]
    public string UsedValue { get; set; }

    public int OrderId { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.History.CreatedOn")]
    public DateTime CreatedOn { get; set; }

    [DoJoinResourceDisplayName("Admin.GiftCards.History.CustomOrderNumber")]
    public string CustomOrderNumber { get; set; }

    #endregion
}