namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record NewOrderItemAM : RequestBodyModel
    {
        public NewOrderItemAM()
        {
            Units = new List<NewOrderUnitAM>();
            Options = new List<NewOrderOptionAM>();
        }
        public int? ComboId { get; set; }

        public int PackageId { get; set; }

        public int ScheduleId { get; set; }

        public int? PickupId { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string Address { get; set; }

        public List<NewOrderUnitAM> Units { get; set; }

        public List<NewOrderOptionAM> Options { get; set; }
    }
}