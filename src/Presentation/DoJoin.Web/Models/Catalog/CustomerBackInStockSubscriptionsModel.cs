using DoJoin.Web.Framework.Models;
using DoJoin.Web.Models.Common;

namespace DoJoin.Web.Models.Catalog;

public partial record CustomerBackInStockSubscriptionsModel : BaseDoJoinModel
{
    public CustomerBackInStockSubscriptionsModel()
    {
        Subscriptions = new List<BackInStockSubscriptionModel>();
    }

    public IList<BackInStockSubscriptionModel> Subscriptions { get; set; }
    public PagerModel PagerModel { get; set; }

    #region Nested classes

    public partial record BackInStockSubscriptionModel : BaseDoJoinEntityModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string SeName { get; set; }
    }

    #endregion
}