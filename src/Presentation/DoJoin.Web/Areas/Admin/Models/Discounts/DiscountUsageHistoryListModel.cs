using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Discounts;

/// <summary>
/// Represents a discount usage history list model
/// </summary>
public partial record DiscountUsageHistoryListModel : BasePagedListModel<DiscountUsageHistoryModel>
{
}