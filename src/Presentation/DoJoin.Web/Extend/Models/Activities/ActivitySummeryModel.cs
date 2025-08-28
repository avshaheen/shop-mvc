using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Web.Extend.Models.Activities
{
    public record ActivitySummeryModel : BaseFrontResponseModel<List<ActivitySummeryAM>>
    {
        public ActivitySummeryModel()
        {
            SeoSection = new SeoSectionModel();
        }
        public SeoSectionModel SeoSection { get; set; }

    }
}
