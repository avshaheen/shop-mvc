namespace DoJoin.Services.Extend.Models.Core.Cart
{
    public partial record CartItemAM : BaseApiEntity
    {
        public CartItemAM()
        {
            Options = new List<CartOptionAM>();
            Units = new List<CartUnitAM>();
        }
        public int? ComboId { get; set; }

        public int ActivityId { get; set; }

        public string ActivityName { get; set; }

        public string TimeZone { get; set; }

        public int? DurationInMinute { get; set; }

        public string ImageUrl { get; set; }

        public int PackageId { get; set; }

        public string PackageName { get; set; }

        public int? PickupId { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string Address { get; set; }

        public int ScheduleId { get; set; }

        public DateTimeOffset Start { get; set; }

        public DateTimeOffset End { get; set; }


        public List<CartUnitAM> Units { get; set; }

        public List<CartOptionAM> Options { get; set; }

        public string Error { get; set; }

        public bool ShowInstallment { get; set; }
    }

}
