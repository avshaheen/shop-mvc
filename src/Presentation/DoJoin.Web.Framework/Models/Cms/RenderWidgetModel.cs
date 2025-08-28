namespace DoJoin.Web.Framework.Models.Cms;

public partial record RenderWidgetModel : BaseDoJoinModel
{
    public Type WidgetViewComponent { get; set; }
    public object WidgetViewComponentArguments { get; set; }
}