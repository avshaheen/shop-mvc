using DoJoin.Web.Framework.UI.Paging;

namespace DoJoin.Web.Extend.Models.Refund
{
    public record RefundCommand : BasePageableModel
    {
        public int OrderId { get; set; }
        public string ReservationCode { get; set; }
    }
}
