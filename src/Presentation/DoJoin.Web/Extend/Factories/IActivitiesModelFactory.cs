using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Extend.Models;
using DoJoin.Web.Extend.Models.Activities;
using DoJoin.Services.Extend.Models.Core.Reviews;

namespace DoJoin.Web.Extend.Factories
{
    public interface IActivitiesModelFactory
    {
        Task<ComboModel> PrepareCombosModelFactoryAsync(BaseResponseModel<ComboAM> response, ComboModel model);
        Task<ExtraDiscountBadgeModel> PrepareExtraDiscountsBadgeModelFactoryAsync(BaseResponseModel<ExtraDiscountBadgeAM> response, ExtraDiscountBadgeModel model);
        Task<ActivityExtraDiscountModel> PrepareExtraDiscountsModelFactoryAsync(BaseResponseModel<List<ActivityExtraDiscountAM>> response, ActivityExtraDiscountModel model);
        Task<ScheduleDateModel> PrepareSchedulesModelFactoryAsync(BaseResponseModel<List<ScheduleDateAM>> response, ScheduleDateModel model);
        Task<PackageModel> PreparePackagesModelFactoryAsync(BaseResponseModel<List<PackageAM>> response, PackageModel model);
        Task<ActivitySummeryModel> PrepareActivitySummeryModelFactoryAsync(
            BaseResponseModel<List<ActivitySummeryAM>> response,
            ActivitySummeryModel model,
             string source = null,
            string refName = null);
        Task<ReletedActivityModel> PrepareRelatedActivitiesModelFactoryAsync(BaseResponseModel<List<ReletedActivityAM>> response, ReletedActivityModel model,int activitiesId);
        Task<ActivityModel> PrepareActivitiesDetailsModelFactoryAsync(BaseResponseModel<ActivityAM> response, ActivityModel model);
        Task<ActivityReviewModel> PrepareActivityReviewsModelFactoryAsync(BaseResponseModel<List<ReviewAM>> response, ActivityReviewModel model);
        Task<string> PrepareExtraDiscountCommandAsync(ExtraDiscountCommand command);
        Task<List<ActivitySummeryAM>> PrepareActivitySummeryModelAsync(List<ActivitySummeryAM> model, bool hasSchedulePromotion, string source = null,string refName = null);
        Task<List<ComboSummeryAM>> PrepareComboSummeryModelAsync(List<ComboSummeryAM> model, bool hasSchedulePromotion, string source = null, string refName = null);
    }

}