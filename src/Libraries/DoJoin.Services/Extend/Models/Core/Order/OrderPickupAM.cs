namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record OrderPickupAM
    {
        public string Address { get; set; }

        public string MovingTime { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }
    }
}