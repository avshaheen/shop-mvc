using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Orders;

/// <summary>
/// Represents a gift card list model
/// </summary>
public partial record GiftCardListModel : BasePagedListModel<GiftCardModel>
{
}