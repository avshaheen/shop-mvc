using DoJoin.Web.Framework.Models;

namespace DoJoin.Plugin.Widgets.WidgetsBlackFridaySpinner.Models;

public record CampaignChargeWalletAM : BaseDoJoinModel
{
    public decimal Amount {  get; set; }
    public int CampaignPrizeId {  get; set; }
    public string PaymentLink {  get; set; }

}