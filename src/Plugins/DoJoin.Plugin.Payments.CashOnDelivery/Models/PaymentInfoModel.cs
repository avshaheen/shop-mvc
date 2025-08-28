using DoJoin.Web.Framework.Models;

namespace DoJoin.Plugin.Payments.CashOnDelivery.Models;

public record PaymentInfoModel : BaseDoJoinModel
{
    public string DescriptionText { get; set; }
}