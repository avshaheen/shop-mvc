using DoJoin.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DoJoin.Plugin.Widgets.QuickOnePageCheckout.Infrastructure
{
    /// <summary>
    /// Represents a filter Checkout Action
    /// </summary>
    public sealed class CheckoutAction : TypeFilterAttribute
    {
        #region Ctor

        /// <summary>
        /// Create instance of the filter Checkout
        /// </summary>
        public CheckoutAction() : base(typeof(CheckoutFilter))
        {
        }

        #endregion

        #region Nested filter

        /// <summary>
        /// Represents a filter enabling filter Checkout
        /// </summary>
        private class CheckoutFilter : IAsyncAuthorizationFilter
        {

            #region Methods

            /// <summary>
            /// Called early in the filter pipeline to confirm request is authorized
            /// </summary>
            /// <param name="context">Action executing context</param>
            /// <returns>A task that represents the asynchronous operation</returns>
            public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
            {
                if (context == null)
                    throw new ArgumentNullException(nameof(context));

                if (context.HttpContext.Request == null)
                    return;

                if (!DataSettingsManager.IsDatabaseInstalled())
                    return;

                //get action and controller names
                var actionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;
                var actionName = actionDescriptor?.ActionName;
                var controllerName = actionDescriptor?.ControllerName;

                //don't validate on the 'Access denied' page
                if (controllerName.Equals("Checkout", StringComparison.InvariantCultureIgnoreCase) &&
                    actionName.Equals("OnePageCheckout", StringComparison.InvariantCultureIgnoreCase))
                {
                    context.Result = new RedirectToActionResult("StartCheckout", "QuickOnePageCheckout", null);
                }
            }

            #endregion
        }

        #endregion
    }
}