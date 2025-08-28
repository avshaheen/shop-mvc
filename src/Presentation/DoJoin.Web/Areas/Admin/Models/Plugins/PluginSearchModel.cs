using Microsoft.AspNetCore.Mvc.Rendering;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Plugins;

/// <summary>
/// Represents a plugin search model
/// </summary>
public partial record PluginSearchModel : BaseSearchModel
{
    #region Ctor

    public PluginSearchModel()
    {
        AvailableLoadModes = new List<SelectListItem>();
        AvailableGroups = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.LoadMode")]
    public int SearchLoadModeId { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.Group")]
    public string SearchGroup { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.FriendlyName")]
    public string SearchFriendlyName { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.Author")]
    public string SearchAuthor { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.LoadMode")]
    public IList<SelectListItem> AvailableLoadModes { get; set; }

    [DoJoinResourceDisplayName("Admin.Configuration.Plugins.Group")]
    public IList<SelectListItem> AvailableGroups { get; set; }

    public bool NeedToRestart { get; set; }

    #endregion
}