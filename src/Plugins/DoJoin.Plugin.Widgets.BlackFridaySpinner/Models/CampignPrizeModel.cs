using DoJoin.Web.Framework.Models;

namespace DoJoin.Plugin.Widgets.WidgetsBlackFridaySpinner.Models;

public partial record CampignPrizeModel: BaseDoJoinEntityModel
{
    public CampignPrizeModel()
    {
        Items = new List<CampignPrizeItemsModel>();
    }

    public int PrizeId {  get; set; }
    public string PrizeName {  get; set; }
    public bool HasSeen {  get; set; }
    public int OrderId {  get; set; }
    public List<CampignPrizeItemsModel> Items { get; set; }

}