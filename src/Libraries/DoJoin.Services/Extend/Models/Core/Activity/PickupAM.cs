namespace DoJoin.Services.Extend.Models.Core.Activity
{
    public partial record PickupAM : BaseApiEntity
    {

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string Address { get; set; }

        public string MovingTime { get; set; }

    }
}
