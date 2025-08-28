using DoJoin.Web.Framework.UI.Paging;

namespace DoJoin.Web.Extend.Models.Activities
{
    public record ExtraDiscountCommand: BasePageableModel
    {
        public int ActivityId { get; set; }
    }
}
