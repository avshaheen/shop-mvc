namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record OrderAM : BaseApiEntity
    {
        public OrderAM()
        {
            Items = new List<OrderItemAM>();
        }

        public DateTimeOffset CreationTime { get; set; }

        public DateTimeOffset? ExpirationTime { get; set; }

        public OrderStatus Status { get; set; }

        public int ItemsCount { get; set; }

        public double TotalAmount { get; set; }

        public double TotalDiscount { get; set; }

        public double AmountPaidByPoint { get; set; }

        public double AmountPaidByWallet { get; set; }

        public double? RemainingAmount { get; set; }
        public double? ServiceFee { get; set; }

        public string PaymentLink { get; set; }

        public string TabbyPaymentLink { get; set; }

        public TabbyState TabbyState { get; set; }
        public TabbyState TamaraState { get; set; }

        public int? CreditNoteId { get; set; }

        public List<OrderItemAM> Items { get; set; }
    }

}
