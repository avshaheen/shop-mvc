using Microsoft.AspNetCore.Mvc;
using DoJoin.Core;
using DoJoin.Core.Domain.Seo;
using DoJoin.Core.Infrastructure;

namespace DoJoin.Web.Framework.Mvc.Routing;

/// <summary>
/// Represents url helper extension methods
/// </summary>
public static class UrlHelperExtensions
{
    /// <summary>
    /// Generate a generic URL for the specified entity type and route values
    /// </summary>
    /// <typeparam name="TEntity">Entity type that supports slug</typeparam>
    /// <param name="urlHelper">URL helper</param>
    /// <param name="values">An object that contains route values</param>
    /// <param name="protocol">The protocol for the URL, such as "http" or "https"</param>
    /// <param name="host">The host name for the URL</param>
    /// <param name="fragment">The fragment for the URL</param>
    /// <returns>The generated URL</returns>
    public static string RouteUrl<TEntity>(this IUrlHelper urlHelper, object values = null, string protocol = null, string host = null, string fragment = null)
        where TEntity : BaseEntity, ISlugSupported
    {
        var dojoinUrlHelper = EngineContext.Current.Resolve<IDoJoinUrlHelper>();
        return dojoinUrlHelper.RouteGenericUrlAsync<TEntity>(values, protocol, host, fragment).Result;
    }

    /// <summary>
    /// Generate a URL for topic by the specified system name
    /// </summary>
    /// <param name="urlHelper">URL helper</param>
    /// <param name="systemName">Topic system name</param>
    /// <param name="protocol">The protocol for the URL, such as "http" or "https"</param>
    /// <param name="host">The host name for the URL</param>
    /// <param name="fragment">The fragment for the URL</param>
    /// <returns>The generated URL</returns>
    public static string RouteTopicUrl(this IUrlHelper urlHelper, string systemName, string protocol = null, string host = null, string fragment = null)
    {
        var dojoinUrlHelper = EngineContext.Current.Resolve<IDoJoinUrlHelper>();
        return dojoinUrlHelper.RouteTopicUrlAsync(systemName, protocol, host, fragment).Result;
    }
}