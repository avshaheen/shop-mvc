using DoJoin.Services.Extend;
using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Web.Extend.Models.Activities
{
    public record ActivityExtraDiscountModel : BaseFrontResponseModel<List<ActivityExtraDiscountAM>>
    {
        public ActivityExtraDiscountModel()
        {
            SeoSection = new SeoSectionModel();
        }
        public SeoSectionModel SeoSection { get; set; }

    }
}
