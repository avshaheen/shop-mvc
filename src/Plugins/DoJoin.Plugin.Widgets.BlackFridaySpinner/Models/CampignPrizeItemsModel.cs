using DoJoin.Web.Framework.Models;

namespace DoJoin.Plugin.Widgets.WidgetsBlackFridaySpinner.Models;

public partial record CampignPrizeItemsModel : BaseDoJoinEntityModel
{
    public int OrderItemId { get; set; }
    public int PackageId { get; set; }
    public string PackageName { get; set; }
    public string ActivityName { get; set; }
    public string ActivityImageUrl { get; set; }
    public int Chance { get; set; }
    public bool Active { get; set; }

}