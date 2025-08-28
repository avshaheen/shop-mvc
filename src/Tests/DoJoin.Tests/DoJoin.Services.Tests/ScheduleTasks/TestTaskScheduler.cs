using Microsoft.Extensions.DependencyInjection;
using DoJoin.Core;
using DoJoin.Core.Configuration;
using DoJoin.Services.ScheduleTasks;
using TaskScheduler = DoJoin.Services.ScheduleTasks.TaskScheduler;

namespace DoJoin.Tests.DoJoin.Services.Tests.ScheduleTasks;

public class TestTaskScheduler : TaskScheduler
{
    public TestTaskScheduler(AppSettings appSettings, IHttpClientFactory httpClientFactory, IScheduleTaskService scheduleTaskService, IServiceScopeFactory serviceScopeFactory, IStoreContext storeContext) : base(appSettings, httpClientFactory, serviceScopeFactory)
    {
    }

    public bool IsInit => _taskThreads.Any();

    public bool IsRun => _taskThreads.All(p => p.IsStarted && !p.IsDisposed);
}