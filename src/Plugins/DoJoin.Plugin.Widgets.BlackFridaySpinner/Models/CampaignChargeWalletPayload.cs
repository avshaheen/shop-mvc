using DoJoin.Services.Extend.Models;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Plugin.Widgets.WidgetsBlackFridaySpinner.Models;

public record CampaignChargeWalletPayload 
{
    public int CampaignId {  get; set; }
    public int NumberOfPersons {  get; set; }
}