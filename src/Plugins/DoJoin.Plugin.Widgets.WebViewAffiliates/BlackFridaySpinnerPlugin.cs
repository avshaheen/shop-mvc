using DoJoin;
using DoJoin.Core;
using DoJoin.Core.Infrastructure;
using DoJoin.Services.Cms;
using DoJoin.Services.Common;
using DoJoin.Services.Configuration;
using DoJoin.Services.Localization;
using DoJoin.Services.Media;
using DoJoin.Services.Plugins;
using DoJoin.Web.Framework.Infrastructure;

namespace DoJoin.Plugin.Widgets.WebViewAffiliates;

/// <summary>
/// PLugin
/// </summary>
public class WebViewAffiliatesPlugin : BasePlugin, IMiscPlugin
{
    protected readonly ILocalizationService _localizationService;
    protected readonly IPictureService _pictureService;
    protected readonly ISettingService _settingService;
    protected readonly IWebHelper _webHelper;
    protected readonly IDoJoinFileProvider _fileProvider;

    public WebViewAffiliatesPlugin(ILocalizationService localizationService,
        IPictureService pictureService,
        ISettingService settingService,
        IWebHelper webHelper,
        IDoJoinFileProvider fileProvider)
    {
        _localizationService = localizationService;
        _pictureService = pictureService;
        _settingService = settingService;
        _webHelper = webHelper;
        _fileProvider = fileProvider;
    }


    /// <summary>
    /// Install plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task InstallAsync()
    {

        await base.InstallAsync();
    }

    /// <summary>
    /// Uninstall plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task UninstallAsync()
    {
        await base.UninstallAsync();
    }

}