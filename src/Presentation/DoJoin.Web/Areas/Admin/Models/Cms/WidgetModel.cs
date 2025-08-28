using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Cms;

/// <summary>
/// Represents a widget model
/// </summary>
public partial record WidgetModel : BaseDoJoinModel, IPluginModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.ContentManagement.Widgets.Fields.FriendlyName")]
    public string FriendlyName { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Widgets.Fields.SystemName")]
    public string SystemName { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Widgets.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Widgets.Fields.IsActive")]
    public bool IsActive { get; set; }

    [DoJoinResourceDisplayName("Admin.ContentManagement.Widgets.Configure")]
    public string ConfigurationUrl { get; set; }

    public string LogoUrl { get; set; }

    public string WidgetViewComponentName { get; set; }

    public RouteValueDictionary WidgetViewComponentArguments { get; set; }

    #endregion
}