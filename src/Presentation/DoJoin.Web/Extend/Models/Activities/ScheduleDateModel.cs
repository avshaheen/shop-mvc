using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Web.Extend.Models.Activities
{
    public record ScheduleDateModel : BaseFrontResponseModel<List<ScheduleDateResultModel>>
    {
        public ScheduleDateModel()
        {
        }

        public int? ComboId { get; set; }
        public JoiningType JoiningType { get; set; }
        public string TimeZone { get; set; }
    }
}
