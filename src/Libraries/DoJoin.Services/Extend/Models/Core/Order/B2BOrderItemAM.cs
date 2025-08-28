
namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record B2BOrderItemAM : BaseApiEntity
    {

        public string ActivityName { get; set; }

        public string FileUrl { get; set; }

        public double Amount { get; set; }

        public OrderItemStatus Status { get; set; }

        public RefundRequestStatus RefundStatus { get; set; }
    }
}