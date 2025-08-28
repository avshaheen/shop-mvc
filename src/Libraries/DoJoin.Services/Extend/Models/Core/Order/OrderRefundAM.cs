namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record OrderRefundAM
    {
        public ReasonType Reason { get; set; }

        public string UserNote { get; set; }

        public bool RefundToWallet { get; set; }
    }
}
