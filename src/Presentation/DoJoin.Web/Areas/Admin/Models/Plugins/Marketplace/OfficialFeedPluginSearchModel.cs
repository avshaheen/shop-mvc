using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Plugins.Marketplace;

/// <summary>
/// Represents a search model of plugins of the official feed
/// </summary>
public partial record OfficialFeedPluginSearchModel : BaseSearchModel
{
    #region Ctor

    public OfficialFeedPluginSearchModel()
    {
        AvailableVersions = new List<SelectListItem>();
        AvailableCategories = new List<SelectListItem>();
        AvailablePrices = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.OfficialFeed.Name")]
    public string SearchName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.OfficialFeed.Version")]
    public int SearchVersionId { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.OfficialFeed.Category")]
    public int SearchCategoryId { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.OfficialFeed.Price")]
    public int SearchPriceId { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.OfficialFeed.Version")]
    public IList<SelectListItem> AvailableVersions { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.OfficialFeed.Category")]
    public IList<SelectListItem> AvailableCategories { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.OfficialFeed.Price")]
    public IList<SelectListItem> AvailablePrices { get; set; }

    #endregion
}