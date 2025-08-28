using DoJoin.Services.Extend.Models.Core.Order;

namespace DoJoin.Services.Extend.Models.Core.Refunds
{
    public partial record RefundRequestAM : BaseApiEntity
    {
        public DateTimeOffset CreationTime { get; set; }

        public RefundRequestStatus Status { get; set; }

        public double Amount { get; set; }

        public bool RefundToWallet { get; set; }

        public int OrderId { get; set; }

        public int OrderItemId { get; set; }

        public int ActivityId { get; set; }

        public string ActivityName { get; set; }

        public string ImageUrl { get; set; }

        public string ReservationCode { get; set; }

    }
}
