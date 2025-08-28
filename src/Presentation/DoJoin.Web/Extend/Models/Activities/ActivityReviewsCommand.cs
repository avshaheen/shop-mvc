using DoJoin.Web.Framework.UI.Paging;

namespace DoJoin.Web.Extend.Models.Activities
{
    public record ActivityReviewsCommand : BasePageableModel
    {
        public int Rate { get; set; }

    }
}
