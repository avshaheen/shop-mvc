using Microsoft.AspNetCore.Hosting;
using Moq;
using DoJoin.Core;
using DoJoin.Core.Infrastructure;
using DoJoin.Services.Plugins;
using DoJoin.Tests.DoJoin.Web.Tests.Public;
using NUnit.Framework;

namespace DoJoin.Tests.DoJoin.Web.Tests;

[TestFixture]
public abstract class WebTest : BaseDoJoinTest
{
    protected WebTest()
    {
        //init plugins
        InitPlugins();
    }

    private void InitPlugins()
    {
        var webHostEnvironment = new Mock<IWebHostEnvironment>();
        webHostEnvironment.Setup(x => x.ContentRootPath).Returns(System.Reflection.Assembly.GetExecutingAssembly().Location);
        webHostEnvironment.Setup(x => x.WebRootPath).Returns(System.IO.Directory.GetCurrentDirectory());
        CommonHelper.DefaultFileProvider = new DoJoinFileProvider(webHostEnvironment.Object);

        Singleton<IPluginsInfo>.Instance = new PluginsInfo(CommonHelper.DefaultFileProvider)
        {
            PluginDescriptors = new List<(PluginDescriptor, bool)>
            {
                (new PluginDescriptor
                {
                    PluginType = typeof(TestWidgetPlugin),
                    SystemName = "TestWidgetPlugin",
                    FriendlyName = "Test widget plugin",
                    Installed = true,
                    ReferencedAssembly = typeof(TestWidgetPlugin).Assembly
                }, true)
            }
        };
    }
}