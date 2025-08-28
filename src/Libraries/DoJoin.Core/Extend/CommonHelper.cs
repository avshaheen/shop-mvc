using System.ComponentModel;
using System.Dynamic;
using System.Globalization;
using System.Net;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using DoJoin.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace DoJoin.Core;
public class NullView : IView
{
    public static readonly NullView Instance = new NullView();

    public string Path => string.Empty;

    /// <returns>A task that represents the asynchronous operation</returns>
    public Task RenderAsync(ViewContext context)
    {
        if (context == null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        return Task.CompletedTask;
    }
}
/// <summary>
/// Represents a common helper
/// </summary>
public partial class CommonHelper
{
    public static string GetPluginResourceFileName(string PluginDirectoryName)
    {
        return ($"~/Plugins/{PluginDirectoryName}/{PluginDirectoryName}.nopres.xml");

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
    private static async Task<string> RenderViewComponentToStringAsync(string componentName, object arguments = null)
    {
        try
        {
            //original implementation: https://github.com/aspnet/Mvc/blob/dev/src/Microsoft.AspNetCore.Mvc.ViewFeatures/Internal/ViewComponentResultExecutor.cs
            //we customized it to allow running from controllers

            if (string.IsNullOrEmpty(componentName))
                throw new ArgumentNullException(nameof(componentName));

            if (EngineContext.Current.Resolve<IActionContextAccessor>() is not IActionContextAccessor actionContextAccessor)
                throw new Exception("IActionContextAccessor cannot be resolved");

            var context = actionContextAccessor.ActionContext;

            //var viewComponentResult = ViewComponent(componentName, arguments);
            var viewComponentResult = new ViewComponentResult();
            viewComponentResult.ViewComponentName = componentName;
            viewComponentResult.Arguments = arguments;

            var _tempDataProvider = EngineContext.Current.Resolve<ITempDataProvider>();

            var viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
            var tempData = new TempDataDictionary(
            context.HttpContext,
            _tempDataProvider);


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
            return $"Faild to load '{componentName}'";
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
    public static async Task<string> ParseStringComponentTagToStringAsync(string text)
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


            var renderedString = await RenderViewComponentToStringAsync(tagBody.Groups[1].Value, args);
            text = text.Replace(detectedTag.Value, renderedString);
        }

        return text;
    }
}