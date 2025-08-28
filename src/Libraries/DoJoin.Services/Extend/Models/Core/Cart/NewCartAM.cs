
namespace DoJoin.Services.Extend.Models.Core.Cart
{
    public partial record NewCartAM :BaseApiEntity
    {
        public NewCartAM()
        {
            Items = new List<NewCartItemAM>();
            Options = new List<NewCartOptionAM>();
            Units = new List<NewCartUnitAM>();
        }
        public bool B2B { get; set; }

        public int? ComboId { get; set; }

        public List<NewCartItemAM> Items { get; set; }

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
