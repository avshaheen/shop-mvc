using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Models.Customer;

public partial record CheckGiftCardBalanceModel : BaseDoJoinModel
{
    public string Result { get; set; }

    public string Message { get; set; }

    [DoJoinResourceDisplayName("ShoppingCart.GiftCardCouponCode.Tooltip")]
    public string GiftCardCode { get; set; }
}