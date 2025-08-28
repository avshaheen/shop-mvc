using DoJoin.Web.Framework;
using DoJoin.Web.Framework.Mvc.Routing;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace DoJoin.Plugin.Widgets.QuickOnePageCheckout.Infrastructure
{
    /// <summary>
    /// Represents plugin route provider
    /// </summary>
    public class RouteProvider : IRouteProvider
    {
        /// <summary>
        /// Register routes
        /// </summary>
        /// <param name="endpointRouteBuilder">Route builder</param>
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            
            endpointRouteBuilder.MapControllerRoute("QOpcCompleteRedirectionPayment", $"QuickOnePageCheckout/QOpcCompleteRedirectionPayment",
                new { controller = "QuickOnePageCheckout", action = "QOpcCompleteRedirectionPayment", area = AreaNames.ADMIN });


        }

        /// <summary>
        /// Gets a priority of route provider
        /// </summary>
        public int Priority => 0;
    }
}
