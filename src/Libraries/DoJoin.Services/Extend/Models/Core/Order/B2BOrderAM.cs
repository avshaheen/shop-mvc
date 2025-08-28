namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record B2BOrderAM : BaseApiEntity
    {
        public B2BOrderAM() { }

        public dynamic TotalAmount { get; set; }

        public OrderStatus Status { get; set; }

        public int ItemsCount { get; set; }

        public DateTimeOffset CreationTime { get; set; }

        public DateTimeOffset? ExpirationTime { get; set; }

        public List<B2BOrderItemAM> Items { get; set; }
    }
}