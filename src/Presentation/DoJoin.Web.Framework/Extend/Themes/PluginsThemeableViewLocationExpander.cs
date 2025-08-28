using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Razor;
using DoJoin.Core.Infrastructure;
using DoJoin.Web.Framework;
using DoJoin.Web.Framework.Themes;
using DoJoin.Services.Plugins;

namespace DoJoin.Plugin.Common.Framework
{
    /// <summary>
    /// Specifies the contracts for a view location expander that is used by Microsoft.AspNetCore.Mvc.Razor.RazorViewEngine instances to determine search paths for a view.
    /// </summary>
    public class PluginsThemeableViewLocationExpander : IViewLocationExpander
    {
        private const string THEME_KEY = "DoJoin.themename";

        /// <summary>
        /// Invoked by a Microsoft.AspNetCore.Mvc.Razor.RazorViewEngine to determine the
        /// values that would be consumed by this instance of Microsoft.AspNetCore.Mvc.Razor.IViewLocationExpander.
        /// The calculated values are used to determine if the view location has changed since the last time it was located.
        /// </summary>
        /// <param name="context">Context</param>
        public void PopulateValues(ViewLocationExpanderContext context)
        {
            //no need to add the themeable view locations at all as the administration should not be themeable anyway
            if (context.AreaName?.Equals(AreaNames.ADMIN) ?? false)
                return;

            context.Values[THEME_KEY] = EngineContext.Current.Resolve<IThemeContext>().GetWorkingThemeNameAsync().Result;
        }

        /// <summary>
        /// Gets access to information about plugins
        /// </summary>
        private static IPluginsInfo PluginsInfo2
        {
            get => Singleton<IPluginsInfo>.Instance;
            set => Singleton<IPluginsInfo>.Instance = value;
        }
        /// <summary>
        /// Invoked by a Microsoft.AspNetCore.Mvc.Razor.RazorViewEngine to determine potential locations for a view.
        /// </summary>
        /// <param name="context">Context</param>
        /// <param name="viewLocations">View locations</param>
        /// <returns>iew locations</returns>
        public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
        {

                //Register Views For all  Plugins
                try
                {
                    var pluginDescriptors = PluginsInfo2.PluginDescriptors.Where(descriptor => descriptor.pluginDescriptor.Installed).ToList();

                foreach (var Plugin in pluginDescriptors)
                    {
                        var PluginFolderName = Plugin.pluginDescriptor.OriginalAssemblyFile.Split("\\", System.StringSplitOptions.None);
                        viewLocations = new[] {
                        $"/{DoJoinPluginDefaults.PathName}/" + PluginFolderName[PluginFolderName.Count() - 2] + "/Views/{1}/{0}.cshtml",
                        $"/{DoJoinPluginDefaults.PathName}/" + PluginFolderName[PluginFolderName.Count() - 2] + "/Views/Shared/{0}.cshtml"

                    }.Concat(viewLocations);

                    //add themes
                    if (context.Values.TryGetValue(THEME_KEY, out string theme))
                    {
                        viewLocations = new[] {
                        $"/{DoJoinPluginDefaults.PathName}/" + PluginFolderName[PluginFolderName.Count() - 2] + $"/Themes/{theme}/Views/{{1}}/{{0}}.cshtml",
                        $"/{DoJoinPluginDefaults.PathName}/" + PluginFolderName[PluginFolderName.Count() - 2] + $"/Themes/{theme}/Views/Shared/{{0}}.cshtml"
                    }.Concat(viewLocations);
                    }

                }
              }
                catch { }

            


            return viewLocations;
        }
    }
}
