using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using DoJoin.Core.Infrastructure;
using DoJoin.Web.Framework.Infrastructure.Extensions;

namespace DoJoin.Web.Framework.Infrastructure;

/// <summary>
/// Represents object for the configuring services on application startup
/// </summary>
public partial class DoJoinProxyStartup : IDoJoinStartup
{
    /// <summary>
    /// Add and configure any of the middleware
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="configuration">Configuration of the application</param>
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration) { }

    /// <summary>
    /// Configure the using of added middleware
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    public void Configure(IApplicationBuilder application)
    {
        application.UseDoJoinProxy();
    }

    /// <summary>
    /// Gets order of this startup configuration implementation
    /// </summary>
    public int Order => -1; // Forwarded headers by HTTP proxy should be applied before calling other middleware.
}