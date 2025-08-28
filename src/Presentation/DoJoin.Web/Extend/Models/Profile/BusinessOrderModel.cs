using DoJoin.Web.Framework.Models;
using DoJoin.Services.Extend.Models.Core.Vendor;

namespace DoJoin.Web.Extend.Models.Profile
{
    public partial record BusinessOrderModel : BaseDoJoinEntityModel
    {
        public BusinessOrderModel() {
            Units = new List<UnitAM>();
            Pickup = new PickupAM();
        }
        public List<UnitAM> Units { get; set; }
        public PickupAM Pickup { get; set; }

        public int OrderId { get; set; }
        public string ActivityName { get; set; }
        public string PackageName { get; set; }
        public double Amount { get; set; }
        public string Status { get; set; }
        public int OrderStatusId { get; set; }
        public string Unit { get; set; }
        public string CreationTime { get; set; }
        public string ScheduleTime { get; set; }
        public string TimeZone { get; set; }
        public string UserPhoneNumber { get; set; }

    }
}
