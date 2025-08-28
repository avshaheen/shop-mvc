using DoJoin.Web.Framework.Models;

namespace DoJoin.Web.Extend.Models.Order
{
    public record NewOrderItem : BaseDoJoinEntityModel
    {
        public int? ComboId { get; set; }

        public int PackageId { get; set; }

        public int ScheduleId { get; set; }

        public int PickupId { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string Address { get; set; }


    }
}
