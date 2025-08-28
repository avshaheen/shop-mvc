using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Messages;

/// <summary>
/// Represents a campaign list model
/// </summary>
public partial record CampaignListModel : BasePagedListModel<CampaignModel>
{
}