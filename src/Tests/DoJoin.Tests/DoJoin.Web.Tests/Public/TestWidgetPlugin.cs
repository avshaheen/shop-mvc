using DoJoin.Services.Cms;
using DoJoin.Services.Plugins;

namespace DoJoin.Tests.DoJoin.Web.Tests.Public;

public class TestWidgetPlugin : BasePlugin, IWidgetPlugin
{
    public bool HideInWidgetList { get; } = false;
    public Task<IList<string>> GetWidgetZonesAsync()
    {
        return Task.FromResult<IList<string>>(new List<string> { "test widget zone" });
    }

    public Type GetWidgetViewComponent(string widgetZone)
    {
        return typeof(TestWidgetPlugin);
    }
}