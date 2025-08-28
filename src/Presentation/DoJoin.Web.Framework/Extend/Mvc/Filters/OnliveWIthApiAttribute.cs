using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Core.Domain.Customers;
using DoJoin.Core.Events;
using DoJoin.Data;
using DoJoin.Services.Authentication;
using DoJoin.Services.Common;
using DoJoin.Services.Customers;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Identity.Account;
using DoJoin.Services.Localization;
using DoJoin.Services.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using ILogger = DoJoin.Services.Logging.ILogger;


namespace DoJoin.Web.Framework.Mvc.Filters;

/// <summary>
/// Represents filter attribute that validates IP address
/// </summary>
public sealed class OnliveWithApiAttribute : TypeFilterAttribute
{
    #region Ctor

    /// <summary>
    /// Create instance of the filter attribute
    /// </summary>
    /// <param name="ignore">Whether to ignore the execution of filter actions</param>
    public OnliveWithApiAttribute(bool ignore = false) : base(typeof(OnliveWithApiFilter))
    {
        IgnoreFilter = ignore;
        Arguments = [ignore];
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets a value indicating whether to ignore the execution of filter actions
    /// </summary>
    public bool IgnoreFilter { get; }

    #endregion


    #region Nested filter

    /// <summary>
    /// Represents a filter that validates IP address
    /// </summary>
    private class OnliveWithApiFilter : IAsyncAuthorizationFilter
    {
        #region Fields

        protected readonly IWorkContext _workContext;
        protected readonly ICustomerService _customerService;
        protected readonly IGenericAttributeService _genericAttributeService;
        protected readonly AppSettings _appSettings;
        protected readonly IApiHelper _apiHelper;
        protected readonly ILogger _logger;
        protected IHttpContextAccessor _httpContextAccessor;
        protected IAuthenticationService _authenticationService;
        protected ICustomerActivityService _customerActivityService;
        protected ILocalizationService _localizationService;
        protected IEventPublisher _eventPublisher;
        protected readonly bool _ignoreFilter;

        #endregion

        #region Ctor

        public OnliveWithApiFilter(
             IWorkContext workContext,
             ICustomerService customerService,
             IGenericAttributeService genericAttributeService,
             AppSettings appSettings,
             IApiHelper apiHelper,
             ILogger logger,
              IHttpContextAccessor httpContextAccessor,
               IAuthenticationService authenticationService,
               ICustomerActivityService customerActivityService,
               ILocalizationService localizationService,
               IEventPublisher eventPublisher,
               bool ignoreFilter
                        )
        {

            _workContext = workContext;
            _customerService = customerService;
            _genericAttributeService = genericAttributeService;
            _appSettings = appSettings;
            _apiHelper = apiHelper;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _authenticationService = authenticationService;
            _customerActivityService = customerActivityService;
            _localizationService = localizationService;
            _eventPublisher = eventPublisher;
            _ignoreFilter = ignoreFilter;

        }

        #endregion

        #region Methods

        /// <summary>
        /// Called asynchronously before the action, after model binding is complete.
        /// </summary>
        /// <param name="context">A context for action filters</param>
        /// <param name="next">A delegate invoked to execute the next action filter or the action itself</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            if (context.HttpContext.Request == null)
                return;

            if (!DataSettingsManager.IsDatabaseInstalled())
                return;

            //check whether this filter has been overridden for the Action
            var actionFilter = context.ActionDescriptor.FilterDescriptors
                .Where(filterDescriptor => filterDescriptor.Scope == FilterScope.Action)
                .Select(filterDescriptor => filterDescriptor.Filter)
                .OfType<CheckAccessPublicStoreAttribute>()
                .FirstOrDefault();

            //ignore filter (the action is available even if navigation is not allowed)
            if (actionFilter?.IgnoreFilter ?? _ignoreFilter)
                return;


            //get action and controller names
            var actionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;
            var actionName = actionDescriptor?.ActionName;
            var controllerName = actionDescriptor?.ControllerName;

            if (string.IsNullOrEmpty(actionName) || string.IsNullOrEmpty(controllerName))
                return;

            //don't validate on the 'Access denied' page
            if (controllerName.Equals("Security", StringComparison.InvariantCultureIgnoreCase) &&
                actionName.Equals("AccessDenied", StringComparison.InvariantCultureIgnoreCase))
            {
                return;
            }

            var customer = await _workContext.GetCurrentCustomerAsync();

            if (await _customerService.IsRegisteredAsync(customer))
            {

                var accessToken = await _genericAttributeService.GetAttributeAsync<string>(customer, nameof(ApplicationTokenAM.AccessToken));
                var refreshTokenExpireTime = await _genericAttributeService.GetAttributeAsync<DateTime>(customer, nameof(ApplicationTokenAM.RefreshTokenExpireTime));
                var accessTokenExpireTime = await _genericAttributeService.GetAttributeAsync<DateTime>(customer, nameof(ApplicationTokenAM.AccessTokenExpireTime));
                var refreshToken = await _genericAttributeService.GetAttributeAsync<string>(customer, nameof(ApplicationTokenAM.RefreshToken));
                var location = new Uri($"{context.HttpContext.Request.Scheme}://{context.HttpContext.Request.Host}{context.HttpContext.Request.Path}{context.HttpContext.Request.QueryString}");

                if (accessTokenExpireTime < DateTime.UtcNow)
                {

                    if (refreshTokenExpireTime > DateTime.UtcNow)
                    {
                        var body = new RenewTokenAM()
                        {
                            AccessToken = accessToken,
                            RefreshToken = refreshToken,
                            PushNotificationToken = "",
                            IncludeClaims = false,
                            IncludeProfile = true

                        };

                        var renewTokenResponse = await _apiHelper.RestSharpAsync<ApplicationTokenAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                            "/Account/RenewToken", HttpMethod.Post, body);

                        if (renewTokenResponse.Success)
                        {
                            await _apiHelper.SyncCustomerAsync(customer, renewTokenResponse.Result.UserProfile, false);
                            await _apiHelper.SetTokensAsync(customer, renewTokenResponse.Result);
                        }

                        else
                        {
                            await _apiHelper.LogOutCustomerAsync(customer);
                            await _logger.WarningAsync("Force signout because can not get renewToken", customer: customer);

                            if (context.HttpContext.Request.ContentType != null)
                                if (context.HttpContext.Request.ContentType.Contains("application/json") || context.HttpContext.Request.ContentType.Contains("application/x-www-form-urlencoded"))
                                {
                                    context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                                    context.HttpContext.Response.ContentType = "application/json";
                                    await context.HttpContext.Response.WriteAsJsonAsync(new BaseResponseModel<object>() { Status = StatusCodes.Status401Unauthorized, Message = "Unauthorized" });
                                }

                            context.Result = new RedirectToRouteResult("Login", new { returnUrl = location.AbsoluteUri, popup = "LoginWithPasswordViewComponent" });

                        }
                    }
                    else
                    {
                        await _apiHelper.LogOutCustomerAsync(customer);
                        await _logger.WarningAsync("Force signout because renewToken expired", customer: customer);

                        if (context.HttpContext.Request.ContentType != null)
                            if (context.HttpContext.Request.ContentType.Contains("application/json") || context.HttpContext.Request.ContentType.Contains("application/x-www-form-urlencoded"))
                            {
                                context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                                context.HttpContext.Response.ContentType = "application/json";
                                await context.HttpContext.Response.WriteAsJsonAsync(new BaseResponseModel<object>() { Status = StatusCodes.Status401Unauthorized, Message = "Unauthorized" });
                            }

                        context.Result = new RedirectToRouteResult("Login", new { returnUrl = location.AbsoluteUri, popup = "LoginWithPasswordViewComponent" });

                    }
                }

                var profileResponse = await _apiHelper.RestSharpAsync<UserProfileAM>(_appSettings.Get<ApiConfig>().BaseUriIdentity,
                  "/profile", HttpMethod.Get);


                if (profileResponse.Status > 400 && profileResponse.Status < 500)
                {
                    await _apiHelper.LogOutCustomerAsync(customer);
                    await _logger.WarningAsync($"Force signout because api response {profileResponse.Status} Unauthorized status", customer: customer);

                    if (context.HttpContext.Request.ContentType != null)
                        if (context.HttpContext.Request.ContentType.Contains("application/json") || context.HttpContext.Request.ContentType.Contains("application/x-www-form-urlencoded"))
                        {
                            context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            context.HttpContext.Response.ContentType = "application/json";
                            await context.HttpContext.Response.WriteAsJsonAsync(new BaseResponseModel<object>() { Status = StatusCodes.Status401Unauthorized, Message = "Unauthorized" });
                        }

                    context.Result = new RedirectToRouteResult("Login", new { returnUrl = location.AbsoluteUri, popup = "LoginWithPasswordViewComponent" });

                }

                if (profileResponse.Success)
                {
                    await _apiHelper.SyncCustomerAsync(customer, profileResponse.Result, false);
                }

            }

        }

        #endregion
    }

    #endregion
}