using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ViewFeatures.Buffers;
using Microsoft.Extensions.Primitives;
using DoJoin.Core;
using DoJoin.Core.Events;
using DoJoin.Core.Http.Extensions;
using DoJoin.Core.Infrastructure;
using DoJoin.Services.Localization;
using DoJoin.Web.Framework.Events;
using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.Filters;
using DoJoin.Web.Framework.UI;
using System.Dynamic;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using DoJoin.Services.Logging;

namespace DoJoin.Web.Framework.Controllers;

/// <summary>
/// Base controller
/// </summary>
[HttpsRequirement]
[PublishModelEvents]
[SignOutFromExternalAuthentication]
[ValidatePassword]
[SaveIpAddress]
[SaveLastActivity]
[SaveLastVisitedPage]
[ForceMultiFactorAuthentication]
public abstract partial class BaseController : Controller
{
    #region Rendering

    /// <summary>
    /// Render component to string
    /// </summary>
    /// <param name="componentType">Component type</param>
    /// <param name="arguments">Arguments</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    protected virtual async Task<string> RenderViewComponentToStringAsync(Type componentType, object arguments = null)
    {
        var helper = new DefaultViewComponentHelper(
            EngineContext.Current.Resolve<IViewComponentDescriptorCollectionProvider>(),
            HtmlEncoder.Default,
            EngineContext.Current.Resolve<IViewComponentSelector>(),
            EngineContext.Current.Resolve<IViewComponentInvokerFactory>(),
            EngineContext.Current.Resolve<IViewBufferScope>());

        using var writer = new StringWriter();
        var context = new ViewContext(ControllerContext, NullView.Instance, ViewData, TempData, writer, new HtmlHelperOptions());
        helper.Contextualize(context);
        var result = await helper.InvokeAsync(componentType, arguments);
        result.WriteTo(writer, HtmlEncoder.Default);
        await writer.FlushAsync();
        return writer.ToString();
    }

    /// <summary>
    /// Render partial view to string
    /// </summary>
    /// <param name="viewName">View name</param>
    /// <param name="model">Model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    protected virtual async Task<string> RenderPartialViewToStringAsync(string viewName, object model)
    {
        //get Razor view engine
        var razorViewEngine = EngineContext.Current.Resolve<IRazorViewEngine>();

        //create action context
        var actionContext = new ActionContext(HttpContext, RouteData, ControllerContext.ActionDescriptor, ModelState);

        //set view name as action name in case if not passed
        if (string.IsNullOrEmpty(viewName))
            viewName = ControllerContext.ActionDescriptor.ActionName;

        //partial view are not part of the controller life cycle.
        //hence, we could no use action filters to intercept the Models being returned
        //as we do in the /DoJoin.Web.Framework/Mvc/Filters/PublishModelEventsAttribute.cs for controllers
        switch (model)
        {
            case BaseDoJoinModel dojoinModel:
                {
                    var eventPublisher = EngineContext.Current.Resolve<IEventPublisher>();

                    //we publish the ModelPrepared event for all models as the BaseDoJoinModel, 
                    //so you need to implement IConsumer<ModelPrepared<BaseDoJoinModel>> interface to handle this event
                    eventPublisher.ModelPreparedAsync(dojoinModel).Wait();
                    break;
                }
            case IEnumerable<BaseDoJoinModel> modelCollection:
                {
                    var eventPublisher = EngineContext.Current.Resolve<IEventPublisher>();

                    //we publish the ModelPrepared event for collection as the IEnumerable<BaseDoJoinModel>, 
                    //so you need to implement IConsumer<ModelPrepared<IEnumerable<BaseDoJoinModel>>> interface to handle this event
                    eventPublisher.ModelPreparedAsync(modelCollection).Wait();
                    break;
                }
        }

        //set model
        ViewData.Model = model;

        //try to get a view by the name
        var viewResult = razorViewEngine.FindView(actionContext, viewName, false);

        if (viewResult.View == null)
        {
            //or try to get a view by the path
            viewResult = razorViewEngine.GetView(null, viewName, false);
            if (viewResult.View == null)
                throw new ArgumentNullException($"{viewName} view was not found");
        }

        await using var stringWriter = new StringWriter();
        var viewContext = new ViewContext(actionContext, viewResult.View, ViewData, TempData, stringWriter, new HtmlHelperOptions());
        await viewResult.View.RenderAsync(viewContext);

        return stringWriter.GetStringBuilder().ToString();
    }
    /// <summary>
    /// Render component to string
    /// </summary>
    /// <param name="componentName">Component name</param>
    /// <param name="arguments">Arguments</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    protected virtual async Task<string> RenderViewComponentToStringAsync(string componentName, object arguments = null)
    {
        //original implementation: https://github.com/aspnet/Mvc/blob/dev/src/Microsoft.AspNetCore.Mvc.ViewFeatures/Internal/ViewComponentResultExecutor.cs
        //we customized it to allow running from controllers

        if (string.IsNullOrEmpty(componentName))
            throw new ArgumentNullException(nameof(componentName));
        try
        {
            if (EngineContext.Current.Resolve<IActionContextAccessor>() is not IActionContextAccessor actionContextAccessor)
                throw new Exception("IActionContextAccessor cannot be resolved");

            var context = actionContextAccessor.ActionContext;

            var viewComponentResult = ViewComponent(componentName, arguments);

            var viewData = ViewData;
            if (viewData == null)
                throw new NotImplementedException();

            var tempData = TempData;
            if (tempData == null)
                throw new NotImplementedException();

            await using var writer = new StringWriter();
            var viewContext = new ViewContext(context, NullView.Instance, viewData, tempData, writer, new HtmlHelperOptions());

            // IViewComponentHelper is stateful, we want to make sure to retrieve it every time we need it.
            var viewComponentHelper = EngineContext.Current.Resolve<IViewComponentHelper>();
            (viewComponentHelper as IViewContextAware)?.Contextualize(viewContext);

            var result = viewComponentResult.ViewComponentType == null ?
                await viewComponentHelper.InvokeAsync(viewComponentResult.ViewComponentName, viewComponentResult.Arguments) :
                await viewComponentHelper.InvokeAsync(viewComponentResult.ViewComponentType, viewComponentResult.Arguments);

            result.WriteTo(writer, HtmlEncoder.Default);
            return writer.ToString();
        }
        catch (Exception ex)
        {
            var _logger = EngineContext.Current.Resolve<ILogger>();
            await _logger.ErrorAsync("Erro While Loading ShortCode viewComponent", ex);
            return "";
        }
    }
    /// <summary>
    /// Render component to string
    /// </summary>
    /// <param name="text">text</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    protected virtual async Task<string> ParseStringComponentTagToStringAsync(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;


        var detectedTags = Regex.Matches(text, "[[Component]*\\](.*?)[[/Component]*\\]");

        foreach (var detectedTag in detectedTags.ToList())
        {
            var tag = detectedTag.Value.Replace("[Component]", string.Empty);
            tag = tag.Replace("[/Component]", string.Empty);
            tag = tag.Replace(" ", string.Empty);
            var tagBody = Regex.Match(tag, @"(^.*)+\(([^)]*)\)");


            dynamic args = new ExpandoObject();

            if (!string.IsNullOrWhiteSpace(tagBody.Groups[2].Value))
            {
                var parseArgs = tagBody.Groups[2].Value.Split(",");
                if (parseArgs.Any())
                    foreach (var arg in parseArgs)
                    {
                        var argVal = arg.Split("=");

                        if (argVal.Any())
                        {
                            var key = argVal.FirstOrDefault();
                            var value = argVal.LastOrDefault();

                            int i = 0;
                            bool result = int.TryParse(value, out i);

                            if (key != null && value != null)
                                ((IDictionary<string, object>)args).Add(key, result ? i : value);
                        }
                    }
            }

            if (!string.IsNullOrEmpty(tagBody.Groups[1].Value))
            {
                var renderedString = await RenderViewComponentToStringAsync(tagBody.Groups[1].Value, args);
                text = text.Replace(detectedTag.Value, renderedString);
            }
        }

        return text;
    }
    #endregion

    #region Notifications

    /// <summary>
    /// Error's JSON data
    /// </summary>
    /// <param name="error">Error text</param>
    /// <returns>Error's JSON data</returns>
    protected JsonResult ErrorJson(string error)
    {
        return Json(new
        {
            error
        });
    }

    /// <summary>
    /// Error's JSON data
    /// </summary>
    /// <param name="errors">Error messages</param>
    /// <returns>Error's JSON data</returns>
    protected JsonResult ErrorJson(object errors)
    {
        return Json(new
        {
            error = errors
        });
    }
    /// <summary>
    /// Display "Edit" (manage) link (in public store)
    /// </summary>
    /// <param name="editPageUrl">Edit page URL</param>
    protected virtual void DisplayEditLink(string editPageUrl)
    {
        var dojoinHtmlHelper = EngineContext.Current.Resolve<IDoJoinHtmlHelper>();

        dojoinHtmlHelper.AddEditPageUrl(editPageUrl);
    }

    #endregion

    #region Localization

    /// <summary>
    /// Add locales for localizable entities
    /// </summary>
    /// <typeparam name="TLocalizedModelLocal">Localizable model</typeparam>
    /// <param name="languageService">Language service</param>
    /// <param name="locales">Locales</param>
    protected virtual async Task AddLocalesAsync<TLocalizedModelLocal>(ILanguageService languageService,
        IList<TLocalizedModelLocal> locales) where TLocalizedModelLocal : ILocalizedLocaleModel
    {
        await AddLocalesAsync(languageService, locales, null);
    }

    /// <summary>
    /// Add locales for localizable entities
    /// </summary>
    /// <typeparam name="TLocalizedModelLocal">Localizable model</typeparam>
    /// <param name="languageService">Language service</param>
    /// <param name="locales">Locales</param>
    /// <param name="configure">Configure action</param>
    protected virtual async Task AddLocalesAsync<TLocalizedModelLocal>(ILanguageService languageService,
        IList<TLocalizedModelLocal> locales, Action<TLocalizedModelLocal, int> configure) where TLocalizedModelLocal : ILocalizedLocaleModel
    {
        foreach (var language in await languageService.GetAllLanguagesAsync(true))
        {
            var locale = Activator.CreateInstance<TLocalizedModelLocal>();
            locale.LanguageId = language.Id;

            configure?.Invoke(locale, locale.LanguageId);

            locales.Add(locale);
        }
    }


    #endregion

    #region Security

    /// <summary>
    /// Access denied view
    /// </summary>
    /// <returns>Access denied view</returns>
    protected virtual IActionResult AccessDeniedView()
    {
        var webHelper = EngineContext.Current.Resolve<IWebHelper>();

        //return Challenge();
        return RedirectToAction("AccessDenied", "Security", new { pageUrl = webHelper.GetRawUrl(Request) });
    }

    /// <summary>
    /// Access denied JSON data
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the access denied JSON data
    /// </returns>
    protected virtual async Task<JsonResult> AccessDeniedJsonAsync()
    {
        var localizationService = EngineContext.Current.Resolve<ILocalizationService>();

        return ErrorJson(await localizationService.GetResourceAsync("Admin.AccessDenied.Description"));
    }

    #endregion

    #region Cards and tabs

    /// <summary>
    /// Save selected card name
    /// </summary>
    /// <param name="cardName">Card name to save</param>
    /// <param name="persistForTheNextRequest">A value indicating whether a message should be persisted for the next request. Pass null to ignore</param>
    public virtual void SaveSelectedCardName(string cardName, bool persistForTheNextRequest = true)
    {
        //keep this method synchronized with
        //"GetSelectedCardName" method of \DoJoin.Web.Framework\Extensions\HtmlExtensions.cs
        ArgumentException.ThrowIfNullOrEmpty(cardName);

        const string dataKey = "dojoin.selected-card-name";
        if (persistForTheNextRequest)
        {
            TempData[dataKey] = cardName;
        }
        else
        {
            ViewData[dataKey] = cardName;
        }
    }

    /// <summary>
    /// Save selected tab name
    /// </summary>
    /// <param name="tabName">Tab name to save; empty to automatically detect it</param>
    /// <param name="persistForTheNextRequest">A value indicating whether a message should be persisted for the next request. Pass null to ignore</param>
    public virtual async Task SaveSelectedTabNameAsync(string tabName = "", bool persistForTheNextRequest = true)
    {
        //default root tab
        SaveSelectedTabName(tabName, await Request.GetFormValueAsync("selected-tab-name"), null, persistForTheNextRequest);
        //child tabs (usually used for localization)
        //Form is available for POST only
        if (!Request.IsPostRequest() || !Request.HasFormContentType)
            return;

        var form = await Request.ReadFormAsync();

        foreach (var item in form)
            if (item.Key.StartsWith("selected-tab-name-", StringComparison.InvariantCultureIgnoreCase))
                SaveSelectedTabName(null, item.Value, item.Key["selected-tab-name-".Length..], persistForTheNextRequest);
    }

    /// <summary>
    /// Save selected tab name
    /// </summary>
    /// <param name="tabName">Tab name to save; empty to automatically detect it</param>
    /// <param name="persistForTheNextRequest">A value indicating whether a message should be persisted for the next request. Pass null to ignore</param>
    /// <param name="selectedTabName">Selected tab name</param>
    /// <param name="dataKeyPrefix">A prefix for child tab to process</param>
    protected virtual void SaveSelectedTabName(string tabName, StringValues selectedTabName, string dataKeyPrefix, bool persistForTheNextRequest)
    {
        //keep this method synchronized with
        //"GetSelectedTabName" method of \DoJoin.Web.Framework\Extensions\HtmlExtensions.cs
        if (string.IsNullOrEmpty(tabName))
            tabName = selectedTabName;

        if (string.IsNullOrEmpty(tabName))
            return;

        var dataKey = "dojoin.selected-tab-name";
        if (!string.IsNullOrEmpty(dataKeyPrefix))
            dataKey += $"-{dataKeyPrefix}";

        if (persistForTheNextRequest)
            TempData[dataKey] = tabName;
        else
            ViewData[dataKey] = tabName;
    }

    #endregion
}