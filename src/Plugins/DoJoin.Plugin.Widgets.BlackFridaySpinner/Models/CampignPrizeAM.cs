using DoJoin.Services.Extend.Models;
using DoJoin.Web.Framework.Models;

namespace DoJoin.Plugin.Widgets.WidgetsBlackFridaySpinner.Models;

public partial record CampignPrizeAM :BaseApiEntity
{
    public CampignPrizeAM()
    {
        Items = new List<CampaignOrderItemCreatedAM>();
    }

    public int PrizeId {  get; set; }
    public string PrizeName {  get; set; }
    public bool HasSeen {  get; set; }
    public int OrderId {  get; set; }
    public List<CampaignOrderItemCreatedAM> Items { get; set; }

}