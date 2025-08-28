using Microsoft.AspNetCore.Hosting;
using Moq;
using DoJoin.Core;
using DoJoin.Core.Infrastructure;
using DoJoin.Data.Configuration;
using DoJoin.Services.Plugins;
using DoJoin.Tests.DoJoin.Services.Tests.Directory;
using DoJoin.Tests.DoJoin.Services.Tests.Discounts;
using DoJoin.Tests.DoJoin.Services.Tests.Payments;
using DoJoin.Tests.DoJoin.Services.Tests.Shipping;
using DoJoin.Tests.DoJoin.Services.Tests.Tax;
using NUnit.Framework;

namespace DoJoin.Tests.DoJoin.Services.Tests;

[TestFixture]
public abstract class ServiceTest : BaseDoJoinTest
{
    protected ServiceTest()
    {
        //init plugins
        InitPlugins();
    }

    private static void InitPlugins()
    {
        var webHostEnvironment = new Mock<IWebHostEnvironment>();
        webHostEnvironment.Setup(x => x.ContentRootPath).Returns(System.Reflection.Assembly.GetExecutingAssembly().Location);
        webHostEnvironment.Setup(x => x.WebRootPath).Returns(System.IO.Directory.GetCurrentDirectory());
        CommonHelper.DefaultFileProvider = new DoJoinFileProvider(webHostEnvironment.Object);

        Environment.SetEnvironmentVariable("ConnectionStrings", Singleton<DataConfig>.Instance.ConnectionString);

        Singleton<IPluginsInfo>.Instance = new PluginsInfo(CommonHelper.DefaultFileProvider)
        {
            PluginDescriptors = new List<(PluginDescriptor, bool)>
            {
                (new PluginDescriptor
                {
                    PluginType = typeof(FixedRateTestTaxProvider),
                    SystemName = "FixedTaxRateTest",
                    FriendlyName = "Fixed tax test rate provider",
                    Installed = true,
                    ReferencedAssembly = typeof(FixedRateTestTaxProvider).Assembly
                }, true),
                (new PluginDescriptor
                {
                    PluginType = typeof(FixedRateTestShippingRateComputationMethod),
                    SystemName = "FixedRateTestShippingRateComputationMethod",
                    FriendlyName = "Fixed rate test shipping computation method",
                    Installed = true,
                    ReferencedAssembly = typeof(FixedRateTestShippingRateComputationMethod).Assembly
                }, true),
                (new PluginDescriptor
                {
                    PluginType = typeof(TestPaymentMethod),
                    SystemName = "Payments.TestMethod",
                    FriendlyName = "Test payment method",
                    Installed = true,
                    ReferencedAssembly = typeof(TestPaymentMethod).Assembly
                }, true),
                (new PluginDescriptor
                {
                    PluginType = typeof(TestDiscountRequirementRule),
                    SystemName = "TestDiscountRequirementRule",
                    FriendlyName = "Test discount requirement rule",
                    Installed = true,
                    ReferencedAssembly = typeof(TestDiscountRequirementRule).Assembly
                }, true),
                (new PluginDescriptor
                {
                    PluginType = typeof(TestExchangeRateProvider),
                    SystemName = "CurrencyExchange.TestProvider",
                    FriendlyName = "Test exchange rate provider",
                    Installed = true,
                    ReferencedAssembly = typeof(TestExchangeRateProvider).Assembly
                }, true)
            }
        };
    }
}