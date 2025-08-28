using DoJoin.Web.Framework.Models;
using DoJoin.Web.Framework.Mvc.ModelBinding;
using DoJoin.Web.Models.Common;

namespace DoJoin.Web.Models.Order;

public partial record CustomerRewardPointsModel : BaseDoJoinModel
{
    public CustomerRewardPointsModel()
    {
        RewardPoints = new List<RewardPointsHistoryModel>();
    }

    public IList<RewardPointsHistoryModel> RewardPoints { get; set; }
    public PagerModel PagerModel { get; set; }
    public int RewardPointsBalance { get; set; }
    public string RewardPointsAmount { get; set; }
    public int MinimumRewardPointsBalance { get; set; }
    public string MinimumRewardPointsAmount { get; set; }

    #region Nested classes

    public partial record RewardPointsHistoryModel : BaseDoJoinEntityModel
    {
        [DoJoinResourceDisplayName("RewardPoints.Fields.Points")]
        public int Points { get; set; }

        [DoJoinResourceDisplayName("RewardPoints.Fields.PointsBalance")]
        public string PointsBalance { get; set; }

        [DoJoinResourceDisplayName("RewardPoints.Fields.Message")]
        public string Message { get; set; }

        [DoJoinResourceDisplayName("RewardPoints.Fields.CreatedDate")]
        public DateTime CreatedOn { get; set; }

        [DoJoinResourceDisplayName("RewardPoints.Fields.EndDate")]
        public DateTime? EndDate { get; set; }
    }

    #endregion
}