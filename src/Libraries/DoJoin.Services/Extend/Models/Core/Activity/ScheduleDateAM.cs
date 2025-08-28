namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record ScheduleDateAM :BaseApiEntity
    {
        public ScheduleDateAM()
        {
            Times = new List<ScheduleTimeAM>();
        }
        public DateTimeOffset Date { get; set; }

        public double MinPrice { get; set; }

        public double MinFinalPrice { get; set; }

        public bool HasSchedulePromotion { get; set; }

        public List<ScheduleTimeAM> Times { get; set; }
    }
}

