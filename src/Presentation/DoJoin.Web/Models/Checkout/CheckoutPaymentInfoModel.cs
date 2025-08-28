using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Checkout;

public partial record CheckoutPaymentInfoModel : BaseDoJoinModel
{
    public Type PaymentViewComponent { get; set; }

    /// <summary>
    /// Used on one-page checkout page
    /// </summary>
    public bool DisplayOrderTotals { get; set; }
}