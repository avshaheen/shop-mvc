using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Models.Checkout;

public partial record CheckoutCompletedModel : BaseDoJoinModel
{
    public int OrderId { get; set; }
    public string CustomOrderNumber { get; set; }
    public bool OnePageCheckoutEnabled { get; set; }
}