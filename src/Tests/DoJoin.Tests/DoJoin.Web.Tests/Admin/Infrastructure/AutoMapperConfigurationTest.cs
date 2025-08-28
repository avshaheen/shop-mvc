using AutoMapper;
using DoJoin.Core.Infrastructure.Mapper;
using DoJoin.Web.Areas.Admin.Infrastructure.Mapper;
using NUnit.Framework;

namespace DoJoin.Tests.DoJoin.Web.Tests.Admin.Infrastructure;

[TestFixture]
public class AutoMapperConfigurationTest
{
    [Test]
    public void ConfigurationIsValid()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile(typeof(AdminMapperConfiguration));
        });

        AutoMapperConfiguration.Init(config);
        AutoMapperConfiguration.MapperConfiguration.AssertConfigurationIsValid();
    }
}