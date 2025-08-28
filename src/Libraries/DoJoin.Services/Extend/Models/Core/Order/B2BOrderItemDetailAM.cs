namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record B2BOrderItemDetailAM : BaseApiEntity
    {
        public B2BOrderItemDetailAM()
        {
            Units = new List<OrderUnitAM>();
        }
        public string OrderId { get; set; }

        public string UserName { get; set; }

        public OrderItemStatus Status { get; set; }

        public double TotalAmount { get; set; }

        public string ReservationCode { get; set; }

        public int ActivityId { get; set; }

        public string ActivityName { get; set; }

        public string TimeZone { get; set; }

        public string PackageName { get; set; }

        public DateTimeOffset Start { get; set; }

        public DateTimeOffset End { get; set; }

        public int? DurationInMinute { get; set; }

        public string FileUrl { get; set; }

        public string ActivityContactNumber { get; set; }

        public string ActivityAddress { get; set; }

        public double ActivityLatitude { get; set; }

        public double ActivityLongitude { get; set; }

        public List<OrderUnitAM> Units { get; set; }
    }
}
