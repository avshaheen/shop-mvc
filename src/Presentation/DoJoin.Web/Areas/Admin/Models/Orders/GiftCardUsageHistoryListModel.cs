using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a gift card usage history list model
/// </summary>
public partial record GiftCardUsageHistoryListModel : BasePagedListModel<GiftCardUsageHistoryModel>
{
}