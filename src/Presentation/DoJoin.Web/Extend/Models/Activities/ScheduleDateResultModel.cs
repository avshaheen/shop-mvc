using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Web.Extend.Models.Activities
{
    public record ScheduleDateResultModel : BaseResultModel
    {
        public ScheduleDateResultModel()
        {
            Times = new List<ScheduleTimeResultModel>();
        }
        public DateTimeOffset Date { get; set; }

        public double MinPrice { get; set; }

        public double MinFinalPrice { get; set; }      
        
        public string MinPriceStr { get; set; }

        public string MinFinalPriceStr { get; set; }

        public bool HasSchedulePromotion { get; set; }

        public List<ScheduleTimeResultModel> Times { get; set; }

    }
}
