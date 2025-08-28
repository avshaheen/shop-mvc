namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record ScheduleTimeAM : BaseApiEntity
    {
        public DateTimeOffset Start { get; set; }

        public DateTimeOffset End { get; set; }

        public int? DurationInMinute { get; set; }

        public int? Capacity { get; set; }
    }
}
