using DoJoin.Services.Extend;
using DoJoin.Services.Extend.Models.Core.Order;

namespace DoJoin.Web.Extend.Models.Order
{
    public record OrderItemDetailResultModel : BaseResultModel
    {
        public OrderItemDetailResultModel()
        {
            Pickup = new OrderPickupAM();
            Units = new List<OrderUnitAM>();
            Options = new List<OrderOptionAM>();
        }

        public OrderItemStatus Status { get; set; }

        public double TotalAmount { get; set; }

        public double DiscountAmount { get; set; }

        public bool Refundable { get; set; }

        public RefundRequestStatus? RefundStatus { get; set; }

        public string ReservationCode { get; set; }

        public int ActivityId { get; set; }

        public string ActivityName { get; set; }

        public string VendorName { get; set; }

        public string TimeZone { get; set; }

        public string ImageUrl { get; set; }

        public string PackageName { get; set; }

        public DateTimeOffset Start { get; set; }

        public DateTimeOffset End { get; set; }

        public int? DurationInMinute { get; set; }
        public string DurationStr { get; set; }

        public string FileUrl { get; set; }

        public string ActivityContactNumber { get; set; }

        public string ActivityAddress { get; set; }

        public double ActivityLatitude { get; set; }

        public double ActivityLongitude { get; set; }

        public double? Rate { get; set; }

        public bool RefundEligible { get; set; }

        public bool ReviewEligible { get; set; }

        public OrderPickupAM Pickup { get; set; }


        public List<OrderUnitAM> Units { get; set; }

        public List<OrderOptionAM> Options { get; set; }

        public int OrderId { get; set; }

        public int? ComboId { get; set; }

        public DateTimeOffset CreationTime { get; set; }

        public double? PickupLatitude { get; set; }

        public double? PickupLongitude { get; set; }

        public string PickupAddress { get; set; }

        public string UserName { get; set; }
    }
}
