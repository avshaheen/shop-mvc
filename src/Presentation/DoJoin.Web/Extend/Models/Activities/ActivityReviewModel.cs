using DoJoin.Services.Extend.Models.Core.Reviews;

namespace DoJoin.Web.Extend.Models.Activities
{
    public record ActivityReviewModel : BaseFrontResponseModel<List<ReviewAM>>
    {
        public ActivityReviewModel()
        {
            SeoSection = new SeoSectionModel();
        }
        public SeoSectionModel SeoSection { get; set; }

    }
}