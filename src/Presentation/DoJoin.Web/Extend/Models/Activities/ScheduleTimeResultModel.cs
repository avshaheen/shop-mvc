using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Web.Extend.Models.Activities
{
    public record ScheduleTimeResultModel : BaseResultModel
    {
        public DateTimeOffset Start { get; set; }
        public string StartStr { get; set; }

        public DateTimeOffset End { get; set; }
        public string EndStr { get; set; }

        public int? DurationInMinute { get; set; }
        public string DurationStr { get; set; }

        public int? Capacity { get; set; }
        public bool Available { get; set; }
        public string Title { get; set; }

    }
}
