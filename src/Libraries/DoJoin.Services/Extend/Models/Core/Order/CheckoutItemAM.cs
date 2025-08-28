namespace DoJoin.Services.Extend.Models.Core.Order
{
    public partial record CheckoutItemAM : BaseApiEntity
    {
        public CheckoutItemAM()
        {
            Units = new List<CheckoutItemUnitAM>();
            Options = new List<CheckoutItemOptionAM>();
        }
        public int ActivityId { get; set; }

        public string ActivityName { get; set; }

        public string ActivityImageUrl { get; set; }

        public double Price { get; set; }

        public double Discount { get; set; }


        public List<CheckoutItemUnitAM> Units { get; set; }

        public List<CheckoutItemOptionAM> Options { get; set; }

        public int Reward { get; set; }
    }
}