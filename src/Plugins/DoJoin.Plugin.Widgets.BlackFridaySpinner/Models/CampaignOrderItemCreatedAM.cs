using DoJoin.Web.Framework.Models;

namespace DoJoin.Plugin.Widgets.WidgetsBlackFridaySpinner.Models;

public record CampaignOrderItemCreatedAM
{
    public int OrderItemId {  get; set; }
    public int PackageId {  get; set; }
    public string PackageName {  get; set; }
    public string ActivityName {  get; set; }
    public string ActivityImageUrl {  get; set; }


}