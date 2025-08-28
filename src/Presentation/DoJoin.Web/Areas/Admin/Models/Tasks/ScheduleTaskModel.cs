using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Web.Areas.Admin.Models.Tasks;

/// <summary>
/// Represents a schedule task model
/// </summary>
public partial record ScheduleTaskModel : BaseDoJoinEntityModel
{
    #region Properties

    [DoJoinResourceDisplayName("Admin.System.ScheduleTasks.Name")]
    public string Name { get; set; }

    [DoJoinResourceDisplayName("Admin.System.ScheduleTasks.Seconds")]
    public int Seconds { get; set; }

    [DoJoinResourceDisplayName("Admin.System.ScheduleTasks.Enabled")]
    public bool Enabled { get; set; }

    [DoJoinResourceDisplayName("Admin.System.ScheduleTasks.StopOnError")]
    public bool StopOnError { get; set; }

    [DoJoinResourceDisplayName("Admin.System.ScheduleTasks.LastStart")]
    public string LastStartUtc { get; set; }

    [DoJoinResourceDisplayName("Admin.System.ScheduleTasks.LastEnd")]
    public string LastEndUtc { get; set; }

    [DoJoinResourceDisplayName("Admin.System.ScheduleTasks.LastSuccess")]
    public string LastSuccessUtc { get; set; }

    #endregion
}