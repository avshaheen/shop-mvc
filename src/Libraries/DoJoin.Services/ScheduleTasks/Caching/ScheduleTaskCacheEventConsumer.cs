using DoJoin.Core.Domain.ScheduleTasks;
using DoJoin.Services.Caching;

namespace DoJoin.Services.ScheduleTasks.Caching;

/// <summary>
/// Represents a schedule task cache event consumer
/// </summary>
public partial class ScheduleTaskCacheEventConsumer : CacheEventConsumer<ScheduleTask>
{
}