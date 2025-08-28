using DoJoin.Web.Framework.Models;
using DoJoin.Web.Models.Common;

namespace DoJoin.Web.Models.Boards;

public partial record CustomerForumSubscriptionsModel : BaseDoJoinModel
{
    public CustomerForumSubscriptionsModel()
    {
        ForumSubscriptions = new List<ForumSubscriptionModel>();
    }

    public IList<ForumSubscriptionModel> ForumSubscriptions { get; set; }
    public PagerModel PagerModel { get; set; }

    #region Nested classes

    public partial record ForumSubscriptionModel : BaseDoJoinEntityModel
    {
        public int ForumId { get; set; }
        public int ForumTopicId { get; set; }
        public bool TopicSubscription { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
    }

    #endregion
}