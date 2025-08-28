
using DoJoin.Services.Extend.Models.Core.Activity;
using DoJoin.Services.Extend.Models.Core.Order;

namespace DoJoin.Services.Extend.Models.Core.Vendor
{
    public record VendorOrderItemAM  : BaseApiEntity
    {
        public VendorOrderItemAM()
        {
            Pickup = new PickupAM();
            Units = new List<UnitAM>();
            Options = new List<OptionAM>();
        }
        public int OrderId { get; set; }

        public string ReservationCode { get; set; }

        public string ActivityName { get; set; }

        public string PackageName { get; set; }

        public double Amount { get; set; }

        public OrderItemStatus Status { get; set; }

        public DateTimeOffset CreationTime { get; set; }

        public DateTimeOffset Start { get; set; }

        public DateTimeOffset End { get; set; }

        public int? DurationInMinute { get; set; }

        public string TimeZone { get; set; }

        public PickupAM Pickup { get; set; }

        public List<UnitAM> Units { get; set; }

        public List<OptionAM> Options { get; set; }

        public string UserPhoneNumber { get; set; }

        public string Username { get; set; }

    }
    public record UnitAM
    {
        public string Name { get; set; }
        public int Step { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public UnitAM()
        {
            Customers = new List<UnitCustomerAM>();
        }
        public List<UnitCustomerAM> Customers { get; set; }
    }
    public record OptionAM
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
    }
    public record PickupAM
    {
        public string Address { get; set; }
        public string MovingTime { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
