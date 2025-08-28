using Microsoft.AspNetCore.Builder;
using DoJoin.Web.Framework.Mvc.Routing;
using DoJoin.Web.Infrastructure;
using Microsoft.AspNetCore.Routing;

namespace DoJoin.Plugin.Widgets.WebViewAffiliates.Infrastructure;

/// <summary>
/// Represents provider that provided basic routes
/// </summary>
public partial class RouteProvider : BaseRouteProvider, IRouteProvider
{
    #region Methods

    /// <summary>
    /// Register routes
    /// </summary>
    /// <param name="endpointRouteBuilder">Route builder</param>
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        //get language pattern
        //it's not needed to use language pattern in AJAX requests and for actions returning the result directly (e.g. file to download),
        //use it only for URLs of pages that the user can go to
        var lang = GetLanguageRoutePattern();

        //Campaign page
        endpointRouteBuilder.MapControllerRoute(name: "ApplyAffiliate",
            pattern: $"{lang}/ApplyAffiliate",
            defaults: new { controller = "WidgetsWebViewAffiliates", action = "ApplyAffiliate" });

    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets a priority of route provider
    /// </summary>
    public int Priority => 0;

    #endregion
}