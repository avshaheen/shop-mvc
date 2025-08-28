using DoJoin.Core.Caching;
using DoJoin.Core.Domain.Common;
using DoJoin.Core.Infrastructure;
using DoJoin.Services.Configuration;
using DoJoin.Services.ScheduleTasks;

namespace DoJoin.Services.Caching;

/// <summary>
/// Clear cache scheduled task implementation
/// </summary>
public partial class ClearCacheTask : IScheduleTask
{
    #region Fields

    protected readonly IStaticCacheManager _staticCacheManager;

    #endregion

    #region Ctor

    public ClearCacheTask(IStaticCacheManager staticCacheManager)
    {
        _staticCacheManager = staticCacheManager;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Executes a task
    /// </summary>
    public async System.Threading.Tasks.Task ExecuteAsync()
    {
        //for clear tag helpers cache
        var settingService = EngineContext.Current.Resolve<ISettingService>();
        var commonSettings = settingService.LoadSetting<CommonSettings>();
        commonSettings.LastSuccessClearCache = DateTime.UtcNow;
        settingService.SaveSetting(commonSettings, settings => settings.LastSuccessClearCache);

        await _staticCacheManager.ClearAsync();
    }

    #endregion
}