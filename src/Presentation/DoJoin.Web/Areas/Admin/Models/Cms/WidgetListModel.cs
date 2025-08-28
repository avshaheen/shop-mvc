using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Areas.Admin.Models.Cms;

/// <summary>
/// Represents a widget list model
/// </summary>
public partial record WidgetListModel : BasePagedListModel<WidgetModel>
{
}