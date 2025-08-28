using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using DoJoin.Core.Infrastructure;
using DoJoin.Web.Framework.Infrastructure.Extensions;

namespace DoJoin.Web.Framework.Infrastructure;

/// <summary>
/// Represents object for the configuring authentication middleware on application startup
/// </summary>
public partial class AuthenticationStartup : IDoJoinStartup
{
    /// <summary>
    /// Add and configure any of the middleware
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="configuration">Configuration of the application</param>
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        //add data protection
        services.AddDoJoinDataProtection();

        //add authentication
        services.AddDoJoinAuthentication();
    }

    /// <summary>
    /// Configure the using of added middleware
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    public void Configure(IApplicationBuilder application)
    {
        //configure authentication
        application.UseDoJoinAuthentication();
    }

    /// <summary>
    /// Gets order of this startup configuration implementation
    /// </summary>
    public int Order => 500; //These middleware are placed between UseRouting and UseEndpoints
}