namespace DoJoin.Services.Extend.Models.Core.Cart
{
    public partial record NewCartItemAM :BaseApiEntity
    {
        public NewCartItemAM()
        {
            Options = new List<NewCartOptionAM>();
            Units = new List<NewCartUnitAM>();
        }
        public int PackageId { get; set; }

        public int ScheduleId { get; set; }

        public int? PickupId { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string Address { get; set; }

        public List<NewCartOptionAM> Options { get; set; }

        public List<NewCartUnitAM> Units { get; set; }
    }
}